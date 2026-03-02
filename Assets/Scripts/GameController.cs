using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class GameController : MonoBehaviour
{
    [Header("Game settings")]
    [SerializeField] float cellSize = 1f;
    [SerializeField] int blocksToSpawnAtStart = 2;
    [SerializeField] float turnDuration = 0.25f;
    [SerializeField] float borderSize = 0.2f;
    [SerializeField] float fieldToCameraSizeRatio = 1.6f;
    [SerializeField] int maxNumber = 2048;
    [SerializeField] float endGameDuration = 2f;
    [SerializeField] float endGameBloomValue = 200f;

    [Header("References")]
    [SerializeField] GameObject blockPrefab;
    [SerializeField] Transform blocksParent;
    [SerializeField] SpriteRenderer fieldSprite;
    [SerializeField] SpriteRenderer fieldShadowSprite;
    [SerializeField] SpriteRenderer fieldBorderSprite;
    [SerializeField] Volume volume;
    [SerializeField] GameObject endGameScreen;
    [SerializeField] GameOverScreen gameOverScreen;
    [SerializeField] GameObject quitGameWindow;
    [SerializeField] CanvasScaler canvasScaler;

    public Block[,] grid;
    Vector2[,] worldGridCoords;
    List<int[]> freeCells = new();
    int gridWidth, gridHeight;
    float bottomLeftCellX;
    float bottomLeftCellY;
    bool allowMoveBlocks = true;
    bool gameOver = false;
    int exitGameState = 0;
    Score score;

    public bool AllowActions => allowMoveBlocks && !gameOver;

    void Awake()
    {
#if UNITY_ANDROID
        canvasScaler.referenceResolution = new Vector2(1080f, 1920f);
#else
        canvasScaler.referenceResolution = new Vector2(1920f, 1080f);
#endif

        score = GetComponent<Score>();
    }

    void Start()
    {
        gridWidth = SettingsController.instance.fieldWidth;
        gridHeight = SettingsController.instance.fieldHeight;

        fieldSprite.size = new Vector2(gridWidth, gridHeight);
        fieldShadowSprite.size = new Vector2(gridWidth, gridHeight);
        fieldBorderSprite.size = new Vector2(gridWidth + borderSize, gridHeight + borderSize);

        grid = new Block[gridWidth, gridHeight];
        worldGridCoords = new Vector2[gridWidth, gridHeight];

        bottomLeftCellX = -gridWidth * 0.5f + cellSize * 0.5f;
        bottomLeftCellY = -gridHeight * 0.5f + cellSize * 0.5f;

        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                worldGridCoords[x, y] = new Vector2(bottomLeftCellX + x * cellSize, bottomLeftCellY + y * cellSize);
            }
        }

        for (int i = 0; i < blocksToSpawnAtStart; i++)
        {
            SpawnBlock();
        }

        // Fit camera to field
        float sizeByHeight = gridHeight * fieldToCameraSizeRatio;
        float sizeByWidth = gridWidth * fieldToCameraSizeRatio / Camera.main.aspect;
        Camera.main.orthographicSize = Mathf.Max(sizeByHeight, sizeByWidth);
    }

    void SpawnBlock()
    {
        GetFreeCells();
        if (freeCells.Count == 0) return;

        int[] chosenCell = freeCells[Random.Range(0, freeCells.Count)];
        Vector2 coords = worldGridCoords[chosenCell[0], chosenCell[1]];
        Vector3 spawnCoords = new(coords.x, coords.y);
        Block newBlock = Instantiate(blockPrefab, spawnCoords, Quaternion.identity, blocksParent).GetComponent<Block>();
        grid[chosenCell[0], chosenCell[1]] = newBlock;
        newBlock.PositionTransitionDuration = turnDuration;
    }

    public void MoveBlocks(Vector2Int movement)
    {
        if (!AllowActions) return;

        bool atLeastOneBlockWasMoved = false;
        int x = 0, y = 0, startX = 0, startY = 0, incrementX = 1, incrementY = 1;
        Func<bool> conditionX = () => x < gridWidth,
                   conditionY = () => y < gridHeight;

        switch (movement.x)
        {
            case -1:
                startX = 1; // Start on second column for less calculations
                conditionX = () => x < gridWidth;
                incrementX = 1;
                break;
            case 1:
                startX = gridWidth - 2; // Start on second column for less calculations
                conditionX = () => x >= 0;
                incrementX = -1;
                break;
        }

        switch (movement.y)
        {
            case -1:
                startY = 1; // Start on second row for less calculations
                conditionY = () => y < gridHeight;
                incrementY = 1;
                break;
            case 1:
                startY = gridHeight - 2; // Start on second row for less calculations
                conditionY = () => y >= 0;
                incrementY = -1;
                break;
        }

        for (x = startX; conditionX(); x += incrementX)
        {
            for (y = startY; conditionY(); y += incrementY)
            {
                bool successfulMovement = ProcessBlockMovement(x, y, movement);
                if (!atLeastOneBlockWasMoved && successfulMovement)
                {
                    atLeastOneBlockWasMoved = true;
                }
            }
        }

        if (atLeastOneBlockWasMoved)
        {
            allowMoveBlocks = false;
            StartCoroutine(WaitForTurnEndRoutine(turnDuration));
        }
    }

    bool ProcessBlockMovement(int gridX, int gridY, Vector2Int movement)
    {
        Block block = grid[gridX, gridY];
        if (block == null) return false; // Empty cell

        Vector2Int newCell = new(gridX + movement.x, gridY + movement.y);
        if (newCell.x < 0 || newCell.x >= gridWidth || newCell.y < 0 || newCell.y >= gridHeight) return false; // Grid out of bounds

        Block nextBlock = grid[newCell.x, newCell.y];
        if (nextBlock == null)
        {
            grid[newCell.x, newCell.y] = block;
            grid[gridX, gridY] = null;
            block.UpdatePosition(worldGridCoords[newCell.x, newCell.y]);
            ProcessBlockMovement(newCell.x, newCell.y, movement);
        }
        else
        {
            if ((nextBlock.Value == block.Value) && !block.WasMergedInCurrentTurn && !nextBlock.WasMergedInCurrentTurn)
            {
                // Merge
                grid[gridX, gridY] = null;
                block.UpdatePosition(worldGridCoords[newCell.x, newCell.y]);
                nextBlock.Value *= 2;
                nextBlock.WasMergedInCurrentTurn = true;
                StartCoroutine(block.AlarmRoutine(() =>
                {
                    score.AddScore(block.Value);
                    Destroy(block.gameObject);
                    nextBlock.EndOfTurn();
                }, turnDuration));

                if (nextBlock.Value == maxNumber)
                {
                    GameOver(true);
                }
            }
            else
            {
                return false;
            }
        }

        return true;
    }

    public void ToggleShowQuitGameConfirmation()
    {
        quitGameWindow.SetActive(!quitGameWindow.activeInHierarchy);
    }

    public void ExitGame()
    {
        TMP_Text quitConfirmationText = GameObject.Find("Confirmation Text").GetComponent<TMP_Text>();
        switch (exitGameState)
        {
            case 0:
                if (Random.value > 0.8f)
                {
                    quitConfirmationText.isRightToLeftText = true;
                }
                else
                {
                    Application.Quit();
                    return;
                }

                break;
            case 1:
                quitConfirmationText.text += "\r\n\r\n.yrroS";
                break;
            case 2:
                Application.Quit();
                break;
        }
        exitGameState++;
    }

    IEnumerator WaitForTurnEndRoutine(float seconds)
    {
        yield return new WaitForSeconds(seconds);

        SpawnBlock();
        
        if (IsTurnAvailable())
        {
            allowMoveBlocks = true;
        }
        else
        {
            GameOver(false);
        }
    }

    void GameOver(bool success)
    {
        gameOver = true;
        if (success)
        {
            if (volume.profile.TryGet(out Bloom bloom))
            {
                DOTween.To(() => bloom.intensity.value, x => bloom.intensity.value = x, endGameBloomValue, endGameDuration)
                    .SetEase(Ease.InCubic)
                    .OnComplete(() => endGameScreen.SetActive(true));
            }
        }
        else
        {
            gameOverScreen.gameObject.SetActive(true);
            gameOverScreen.Activate();
        }
    }

    bool IsTurnAvailable()
    {
        GetFreeCells();
        if (freeCells.Count > 0) return true;

        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                Block block = grid[x, y];
                Block nextBlock;
                if (x + 1 < gridWidth)
                {
                    nextBlock = grid[x + 1, y];
                    if (block.Value == nextBlock.Value) return true;
                }
                if (y + 1 < gridHeight)
                {
                    nextBlock = grid[x, y + 1];
                    if (block.Value == nextBlock.Value) return true;
                }
            }
        }

        return false;
    }

    void GetFreeCells()
    {
        freeCells.Clear();

        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                Block block = grid[x, y];
                if (block == null)
                {
                    int[] freeCell = { x, y };
                    freeCells.Add(freeCell);
                }
            }
        }
    }
}