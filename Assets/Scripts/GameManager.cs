using UnityEngine;
using TMPro; // This line is required to talk to TextMeshPro UI!

public class GameManager : MonoBehaviour
{
    public int score = 0;
    public TextMeshProUGUI scoreText; // This variable will hold our UI Text

    void Start()
    {
        // Make sure the score reads 0 when the game starts
        UpdateScoreUI();
    }

    // This is a custom method the bricks will call when they die
    public void AddScore(int points)
    {
        score += points;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        scoreText.text = "Score: " + score;
    }
}