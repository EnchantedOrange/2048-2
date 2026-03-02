using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class GameOverScreen : MonoBehaviour
{
    [SerializeField] Image panel;
    [SerializeField] GameObject gameOverText;
    [SerializeField] GameObject restartButton;

    public void Activate()
    {
        panel.DOFade(.6f, 1f).OnComplete(() =>
        {
            gameOverText.SetActive(true);
            restartButton.SetActive(true);
        });
    }
}