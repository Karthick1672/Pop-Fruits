using UnityEngine;
using UnityEngine.UI;

public class Fruits : MonoBehaviour
{
    Rigidbody rb;
    float SpinSpeed = 100f;
    public Vector3 rotationSpeed;
    private GameObject Score;
    private GameObject ScoreManager;

    public GameObject FruitSlash;
    public AudioSource Slice;
    public AudioSource Error;

    int point = 0;
    private void Start()
    {
        //rb = GetComponent<Rigidbody>();

        //rb.sleepThreshold = 0;

        //Vector3 randomSpinSpeed = new Vector3(
        //    Random.Range(-SpinSpeed, SpinSpeed),
        //    0f,
        //    //Random.Range(-SpinSpeed, SpinSpeed),
        //    Random.Range(-SpinSpeed, SpinSpeed)
        //);

        //rb.AddTorque(randomSpinSpeed,ForceMode.Impulse);


        rotationSpeed = new Vector3(
            Random.Range(-500f, 500f),
            0f,
            Random.Range(-500f, 500f));
        Score = GameObject.Find("Score");
        ScoreManager = GameObject.Find("ScoreManager");

    }

    private void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }


    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Hit"))
        {
            //Slice.Play();  it destroy if the gameObject is Destroyed

            AudioSource.PlayClipAtPoint(Slice.clip, transform.position);
            point = ScoreManager.GetComponent<ScoreManager>().pointed;
            point++;
            Instantiate(FruitSlash, transform.position, Quaternion.identity);

            ScoreManager.GetComponent<ScoreManager>().pointed = point;
            Score.GetComponent<Text>().text = "Fruits:" + point;
            Destroy(gameObject);
        }

        if(other.CompareTag("Finish"))
        {
            AudioSource.PlayClipAtPoint(Error.clip, transform.position);
            Destroy(gameObject);
        }
    }
    public void Exploded()
    {
        Instantiate(FruitSlash, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
