//using UnityEngine;
//using UnityEngine.UI;

//public class Fruits : MonoBehaviour
//{
//    Rigidbody rb;
//    float SpinSpeed = 100f;
//    public Vector3 rotationSpeed;
//    private GameObject Score;
//    private GameObject ScoreManager;

//    public GameObject FruitSlash;
//    public AudioSource Slice;
//    public AudioSource Error;

//    int point = 0;
//    private void Start()
//    {
//        //rb = GetComponent<Rigidbody>();

//        //rb.sleepThreshold = 0;

//        //Vector3 randomSpinSpeed = new Vector3(
//        //    Random.Range(-SpinSpeed, SpinSpeed),
//        //    0f,
//        //    //Random.Range(-SpinSpeed, SpinSpeed),
//        //    Random.Range(-SpinSpeed, SpinSpeed)
//        //);

//        //rb.AddTorque(randomSpinSpeed,ForceMode.Impulse);


//        rotationSpeed = new Vector3(
//            Random.Range(-500f, 500f),
//            0f,
//            Random.Range(-500f, 500f));
//        Score = GameObject.Find("Score");
//        ScoreManager = GameObject.Find("ScoreManager");

//    }

//    private void Update()
//    {
//        transform.Rotate(rotationSpeed * Time.deltaTime);
//    }


//    private void OnTriggerEnter(Collider other)
//    {
//        if(other.CompareTag("Hit"))
//        {
//            //Slice.Play();  it destroy if the gameObject is Destroyed

//            AudioSource.PlayClipAtPoint(Slice.clip, transform.position);
//            point = ScoreManager.GetComponent<ScoreManager>().pointed;
//            point++;
//            Instantiate(FruitSlash, transform.position, Quaternion.identity);

//            ScoreManager.GetComponent<ScoreManager>().pointed = point;
//            Score.GetComponent<Text>().text = "Fruits:" + point;
//            Destroy(gameObject);
//        }

//        if(other.CompareTag("Finish"))
//        {
//            AudioSource.PlayClipAtPoint(Error.clip, transform.position);
//            Destroy(gameObject);
//        }
//    }
//    public void Exploded()
//    {
//        Instantiate(FruitSlash, transform.position, Quaternion.identity);
//        Destroy(gameObject);
//    }
//}


using UnityEngine;
using UnityEngine.UI;

public class Fruits : MonoBehaviour
{
    [Header("Fruit Rotation")]
    public Vector3 rotationSpeed;

    [Header("Effects")]
    public GameObject FruitSlash;

    [Header("Audio")]
    public AudioSource Slice;
    public AudioSource Error;

    private ScoreManager scoreManager;
    private Text scoreText;

    private bool hasProcessed = false;

    private void Start()
    {
        // Random fruit rotation.
        rotationSpeed = new Vector3(
            Random.Range(-500f, 500f),
            0f,
            Random.Range(-500f, 500f)
        );

        // Find score manager.
        GameObject managerObject = GameObject.Find("ScoreManager");

        if (managerObject != null)
        {
            scoreManager = managerObject.GetComponent<ScoreManager>();
        }
        else
        {
            Debug.LogError("ScoreManager GameObject not found!");
        }

        // Find score UI.
        GameObject scoreObject = GameObject.Find("Score");

        if (scoreObject != null)
        {
            scoreText = scoreObject.GetComponent<Text>();
        }
        else
        {
            Debug.LogWarning("Score UI GameObject not found!");
        }
    }

    private void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasProcessed)
            return;

        // Fruit sliced.
        if (other.CompareTag("Hit"))
        {
            hasProcessed = true;

            // Play slicing sound.
            PlaySound(Slice);

            // Increase score.
            if (scoreManager != null)
            {
                scoreManager.pointed++;

                // Update score UI.
                if (scoreText != null)
                {
                    scoreText.text = "Fruits:" + scoreManager.pointed;
                }
            }

            // Create fruit slash effect.
            CreateSlashEffect();

            Destroy(gameObject);
        }

        // Fruit reaches finish.
        else if (other.CompareTag("Finish"))
        {
            hasProcessed = true;

            // Play error sound.
            PlaySound(Error);

            Destroy(gameObject);
        }
    }

    // Called when a bomb explodes.
    public void Exploded()
    {
        if (hasProcessed)
            return;

        hasProcessed = true;

        CreateSlashEffect();

        Destroy(gameObject);
    }

    // Create slash particle effect.
    private void CreateSlashEffect()
    {
        if (FruitSlash != null)
        {
            Instantiate(
                FruitSlash,
                transform.position,
                Quaternion.identity
            );
        }
    }

    // Safely play audio.
    private void PlaySound(AudioSource audioSource)
    {
        if (audioSource != null && audioSource.clip != null)
        {
            AudioSource.PlayClipAtPoint(
                audioSource.clip,
                transform.position
            );
        }
    }
}
