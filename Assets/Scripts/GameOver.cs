using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOver : MonoBehaviour
{
    [Header("UI References")]
    public GameObject gameOverUI;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI livesText;
    public GameObject nextLevelButton;

    [Header("Effects")]
    public GameObject blurVolume;
    public ParticleSystem winParticles;

    [Header("Game Stats")]
    public int startingLives = 5;
    private int currentLives;

    // NEW: Settings for the color changing and blinking!
    [Header("Lives UI Settings")]
    [Tooltip("Left side is 0 lives (Red), Right side is Max lives (Green)")]
    public Gradient livesGradient;
    public float blinkSpeed = 4f;
    private Color currentLivesColor; // Remembers what color the text should be

    [Header("Ball Reset Settings")]
    public Rigidbody ballRigidbody;
    public Transform paddleTransform;
    public Vector3 ballOffset = new Vector3(0, 1f, 0);

    private int totalBricks = 0;
    private int score = 0;

    private bool isPaused = false;
    private bool isGameOver = false;

    void Start()
    {
        gameOverUI.SetActive(false);
        if (blurVolume != null) blurVolume.SetActive(false);
        Time.timeScale = 1f;

        currentLives = startingLives;
        UpdateLivesUI();

        UpdateScoreUI();
        UpdateLevelUI();
    }

    void Update()
    {
        // NEW: Blinking logic for the last life!
        if (currentLives == 1 && livesText != null && !isPaused && !isGameOver)
        {
            // PingPong creates a number that bounces between 0.2 and 1.0
            // We use 0.2 so the text doesn't turn completely invisible!
            float alpha = Mathf.Clamp(Mathf.PingPong(Time.time * blinkSpeed, 1f), 0.2f, 1f);

            // Apply the flashing alpha to our stored color
            livesText.color = new Color(currentLivesColor.r, currentLivesColor.g, currentLivesColor.b, alpha);
        }
        else if (livesText != null && livesText.color.a != 1f)
        {
            // Safety catch: if we pause, win, or have more than 1 life, force the text to be solid
            livesText.color = new Color(currentLivesColor.r, currentLivesColor.g, currentLivesColor.b, 1f);
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isGameOver) return;

            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void LoseLife()
    {
        currentLives--;
        UpdateLivesUI();

        if (currentLives <= 0)
        {
            TriggerGameOver();
        }
        else
        {
            Debug.Log("Life lost! " + currentLives + " lives remaining.");
            ResetBall();
        }
    }

    void ResetBall()
    {
        if (ballRigidbody != null && paddleTransform != null)
        {
            ballRigidbody.velocity = Vector3.zero;
            ballRigidbody.angularVelocity = Vector3.zero;
            ballRigidbody.transform.position = paddleTransform.position + ballOffset;
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;

        gameOverUI.SetActive(true);
        if (blurVolume != null) blurVolume.SetActive(true);

        int currentLevelIndex = SceneManager.GetActiveScene().buildIndex;
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        if (nextLevelButton != null)
        {
            if (unlockedLevel > currentLevelIndex)
            {
                nextLevelButton.SetActive(true);
            }
            else
            {
                nextLevelButton.SetActive(false);
            }
        }

        titleText.text = "PAUSED";
        titleText.color = Color.white;
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;

        gameOverUI.SetActive(false);
        if (blurVolume != null) blurVolume.SetActive(false);
    }

    public void RegisterBrick() { totalBricks++; }

    public void RemoveBrick()
    {
        totalBricks--;
        if (totalBricks <= 0) TriggerWin();
    }

    public void TriggerGameOver()
    {
        isGameOver = true;

        gameOverUI.SetActive(true);
        if (blurVolume != null) blurVolume.SetActive(true);
        if (nextLevelButton != null) nextLevelButton.SetActive(false);

        titleText.text = "GAME OVER";
        titleText.color = Color.red;
        Time.timeScale = 0f;
    }

    private void TriggerWin()
    {
        isGameOver = true;

        int currentLevelIndex = SceneManager.GetActiveScene().buildIndex;
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        if (currentLevelIndex >= unlockedLevel)
        {
            PlayerPrefs.SetInt("UnlockedLevel", currentLevelIndex + 1);
            PlayerPrefs.Save();
        }

        gameOverUI.SetActive(true);
        if (blurVolume != null) blurVolume.SetActive(true);
        if (nextLevelButton != null) nextLevelButton.SetActive(true);

        if (winParticles != null)
        {
            var main = winParticles.main;
            main.useUnscaledTime = true;
            winParticles.Play();
        }

        titleText.text = "CONGRATULATIONS!";
        titleText.color = Color.green;
        Time.timeScale = 0f;
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        int nextLevelIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextLevelIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextLevelIndex);
        }
        else
        {
            Debug.Log("Game Completed! Returning to Main Menu.");
            SceneManager.LoadScene("MainMenu");
        }
    }

    public void RetryGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Debug.Log("Returning to Main Menu...");
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void AddScore(int points)
    {
        score += points;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    // NEW: Evaluates the gradient based on the percentage of lives left
    void UpdateLivesUI()
    {
        if (livesText != null)
        {
            livesText.text = "Lives: " + currentLives;

            // Figure out our health percentage (e.g., 3 lives out of 5 = 0.6)
            float lifePercentage = (float)currentLives / (float)startingLives;

            // Ask the Gradient what color sits at that percentage
            currentLivesColor = livesGradient.Evaluate(lifePercentage);

            // Apply it to the text!
            livesText.color = currentLivesColor;
        }
    }

    void UpdateLevelUI()
    {
        if (levelText != null)
        {
            int currentLevelIndex = SceneManager.GetActiveScene().buildIndex;
            levelText.text = "Level " + currentLevelIndex;
        }
    }
}