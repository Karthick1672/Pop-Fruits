//using UnityEngine;

//public class ScoreManager : MonoBehaviour
//{
//    public int pointed = 0;
//    int a = 0;


//    private void Awake()
//    {
//        DontDestroyOnLoad(gameObject);
//    }
//    public void PauseResume()
//    {
//        a++;
//        if (a % 2 == 0)
//        {
//            Time.timeScale = 1;
//        }
//        else
//        {
//            Time.timeScale = 0;
//        }
//    }

//    //private void Update()
//    //{
//    //    print(pointed);
//    //}
//}



using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public int pointed = 0;

    private static ScoreManager instance;
    private bool isPaused = false;

    private void Awake()
    {
        // Prevent duplicate ScoreManagers.
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        // Keep ScoreManager between scenes.
        DontDestroyOnLoad(gameObject);

        // Ensure game starts normally.
        Time.timeScale = 1f;
        isPaused = false;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Reset pause state after loading a new scene.
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1f;
        isPaused = false;
    }

    // Pause or resume the game.
    public void PauseResume()
    {
        isPaused = !isPaused;

        Time.timeScale = isPaused ? 0f : 1f;
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
            Time.timeScale = 1f;
        }
    }
}
