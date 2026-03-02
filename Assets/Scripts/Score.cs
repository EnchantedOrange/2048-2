using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    [SerializeField] TMP_Text scoreText;
    [SerializeField] string scoreString = "Score: ";

    int score = 0;

    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = scoreString + score.ToString();
    }
}
