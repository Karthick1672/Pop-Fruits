using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HighScore : MonoBehaviour
{
    private GameObject ScoreManager;
    private GameObject Score;
    private int Point = 0;

    private void Start()
    {
        Score = GameObject.Find("HighScore");
        ScoreManager = GameObject.Find("ScoreManager");
        Point = ScoreManager.GetComponent<ScoreManager>().pointed;
        Score.GetComponent<Text>().text = "High Score: " + Point;
    }
    void Update()
    {
        
    }

    public void Restart()
    {
        ScoreManager.GetComponent<ScoreManager>().pointed = 0;
        SceneManager.LoadScene("Lvl1");
    }


}
