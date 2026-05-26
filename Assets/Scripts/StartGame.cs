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

    void Update()
    {
        if (Input.touchCount > 0)
        {

            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                GetComponent<MeshRenderer>().enabled = false;
                Sparkle.Pause();
                Canvas.SetActive(false);
                Star.SetActive(false);
              
                MediumExplosion.Play();
                Instantiate(Explosion,transform.position,Quaternion.identity);
                Invoke("StartGameLvl1", 2f);
            }

        }
    }

    void StartGameLvl1()
    {
        SceneManager.LoadScene("Lvl1");
    }
}
