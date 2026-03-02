using System;
using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class Block : MonoBehaviour
{
    [SerializeField] TMP_Text text;
    [SerializeField] SpriteRenderer background;
    [SerializeField] float colorTransitionDuration = 1f;
    [SerializeField] float colorStep = 0.1f;

    public int Value { get; set; } = 2;
    public float PositionTransitionDuration { get; set; }
    public bool WasMergedInCurrentTurn { get; set; } = false;

    public void EndOfTurn()
    {
        Color startColor = background.color;
        Color.RGBToHSV(startColor, out float h, out float s, out float v);
        h = (h + colorStep) % 1f;
        background.DOColor(Color.HSVToRGB(h, s, v), colorTransitionDuration);
        text.text = Value.ToString();
        WasMergedInCurrentTurn = false;
    }

    public void UpdatePosition(Vector2 coords)
    {
        transform.DOMove(new Vector3(coords.x, coords.y, transform.localPosition.z), PositionTransitionDuration)
            .SetEase(Ease.InOutCubic);
    }

    public IEnumerator AlarmRoutine(Action callback, float delay)
    {
        yield return new WaitForSeconds(delay);

        callback?.Invoke();
    }
}