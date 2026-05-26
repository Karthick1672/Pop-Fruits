using UnityEngine;
using UnityEngine.UI;

public class Fruits : MonoBehaviour
{
    Rigidbody rb;
    float SpinSpeed = 10f;
    private GameObject Score;
    private GameObject ScoreManager;

    public GameObject FruitSlash;
    public AudioSource Slice;
    public AudioSource Error;

    int point = 0;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        Vector3 randomSpinSpeed = new Vector3(
            Random.Range(-SpinSpeed, SpinSpeed),
            0f,
            //Random.Range(-SpinSpeed, SpinSpeed),
            Random.Range(-SpinSpeed, SpinSpeed)
        );
        
        rb.AddTorque(randomSpinSpeed);

        Score = GameObject.Find("Score");
        ScoreManager = GameObject.Find("ScoreManager");

    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.transform.tag == "Hit")
        {
            //Slice.Play();  it destroy if the gameObject is Destroyed

            AudioSource.PlayClipAtPoint(Slice.clip, transform.position);
            point = ScoreManager.GetComponent<ScoreManager>().pointed;
            point++;
            Instantiate(FruitSlash,transform.position,Quaternion.identity);
            
            ScoreManager.GetComponent<ScoreManager>().pointed = point;
            Score.GetComponent<Text>().text = "Fruits:" + point;
            Destroy(gameObject);
        }
        if (collision.transform.tag == "Finish")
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
