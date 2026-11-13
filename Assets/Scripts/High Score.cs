
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HighScore : MonoBehaviour
{
    private ScoreManager scoreManager;
    private GameObject score;

    private const string HighScoreKey = "PopFruit_HighScore";

    private void Start()
    {
        score = GameObject.Find("HighScore");

        scoreManager = FindFirstObjectByType<ScoreManager>();

        if (scoreManager == null)
        {
            Debug.LogError("ScoreManager not found!");
            return;
        }

        int currentScore = scoreManager.pointed;
        int savedHighScore = PlayerPrefs.GetInt(HighScoreKey, 0);

        if (currentScore > savedHighScore)
        {
            savedHighScore = currentScore;

            PlayerPrefs.SetInt(HighScoreKey, savedHighScore);
            PlayerPrefs.Save();
        }

        if (score != null)
        {
            Text scoreText = score.GetComponent<Text>();

            if (scoreText != null)
            {
                scoreText.text = "High Score: " + savedHighScore;
            }
        }
    }

    public void Restart()
    {
        if (scoreManager != null)
        {
            scoreManager.pointed = 0;

            // Destroy the old persistent manager.
            Destroy(scoreManager.gameObject);
        }

        // Return to the start screen.
        Time.timeScale = 1f;
        SceneManager.LoadScene("Lvl0");
    }
}
