using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ControlsManager : MonoBehaviour
{
    [SerializeField] float swipeTreshold = 50f;

    GameController gameController;
    Vector2 startPosition;
    bool allowSwipe = true;

    void Awake()
    {
        gameController = GetComponent<GameController>();
    }

    public void OnKeyPress(InputAction.CallbackContext context)
    {
        Vector2 input = context.ReadValue<Vector2>();
        if (input.x != 0) input.x = Mathf.Sign(input.x);
        if (input.y != 0) input.y = Mathf.Sign(input.y);
        Vector2Int movement = Vector2Int.RoundToInt(input);

        if (movement.x == 0 && movement.y == 0) return;
        if (movement.x != 0 && movement.y != 0) return;

        gameController.MoveBlocks(movement);
    }

    public void OnTouchStart(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            Vector2 pos = Touchscreen.current.primaryTouch.position.ReadValue();

            if (IsTouchOverUI(pos))
            {
                allowSwipe = false;
                return;
            }

            startPosition = pos;
        }
        else if (context.canceled)
        {
            allowSwipe = true;
            startPosition.x = 0f;
            startPosition.y = 0f;
        }
    }

    public void OnTouchMove(InputAction.CallbackContext context)
    {
        if (!allowSwipe || !context.performed || startPosition.magnitude == 0f) return;

        Vector2 currentPosition = context.ReadValue<Vector2>();
        Vector2 delta = currentPosition - startPosition;

        if (delta.magnitude < swipeTreshold) return;

        Vector2Int movement = new(0, 0);

        if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
        {
            movement.x = (int)Mathf.Sign(delta.x);
        }
        else
        {
            movement.y = (int)Mathf.Sign(delta.y);
        }

        allowSwipe = false;

        gameController.MoveBlocks(movement);
    }

    bool IsTouchOverUI(Vector2 screenPosition)
    {
        PointerEventData pointerEventData = new(EventSystem.current);
        pointerEventData.position = screenPosition;
        List<RaycastResult> raycastResults = new();
        EventSystem.current.RaycastAll(pointerEventData, raycastResults);
        return raycastResults.Count > 0;
    }
}