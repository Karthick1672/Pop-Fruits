using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public int pointed = 0;
    int a = 0;


    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
    public void PauseResume()
    {
        a++;
        if (a % 2 == 0)
        {
            Time.timeScale = 1;
        }
        else
        {
            Time.timeScale = 0;
        }
    }

    //private void Update()
    //{
    //    print(pointed);
    //}
}
