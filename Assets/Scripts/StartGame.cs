
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    public GameObject Explosion;
    public AudioSource MediumExplosion;
    public AudioSource Sparkle;
    public GameObject Canvas;
    public GameObject Star;

    private Rigidbody rb;
    private bool gameStarted = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        Vector3 randomSpinSpeed = new Vector3(
            Random.Range(-400f, 400f),
            Random.Range(-400f, 400f),
            Random.Range(-400f, 400f)
        );

        rb.AddTorque(randomSpinSpeed);
    }

    private void Update()
    {
        // Desktop mouse click
        bool mousePressed = Input.GetMouseButtonDown(0);

        // Mobile touch
        bool touchPressed = false;

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            touchPressed = touch.phase == TouchPhase.Began;
        }

        if ((mousePressed || touchPressed) && !gameStarted)
        {
            StartGameNow();
        }
    }

    private void StartGameNow()
    {
        gameStarted = true;

        GetComponent<MeshRenderer>().enabled = false;

        if (Sparkle != null)
            Sparkle.Pause();

        if (Canvas != null)
            Canvas.SetActive(false);

        if (Star != null)
            Star.SetActive(false);

        if (MediumExplosion != null)
            MediumExplosion.Play();

        if (Explosion != null)
            Instantiate(Explosion, transform.position, Quaternion.identity);

        Invoke(nameof(StartGameLvl1), 2f);
    }

    private void StartGameLvl1()
    {
        SceneManager.LoadScene("Lvl1");
    }
}
