using UnityEngine;
using UnityEngine.SceneManagement;


public class Bomb : MonoBehaviour
{

    Rigidbody rb;
    float SpinSpeed = 10f;
    public GameObject Explosion;
    public AudioSource MeduimExplosion;
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        Vector3 randomSpinSpeed = new Vector3(
            Random.Range(-SpinSpeed, SpinSpeed),
            Random.Range(-SpinSpeed, SpinSpeed),
            Random.Range(-SpinSpeed, SpinSpeed)
        );
        rb.AddTorque(randomSpinSpeed);

    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Hit"))
        {
            Instantiate(Explosion, transform.position, Quaternion.identity);
            AudioSource.PlayClipAtPoint(MeduimExplosion.clip, transform.position);
            Invoke(nameof(RestartLvl), 1f);

            GetComponent<MeshRenderer>().enabled = false;
            GetComponent<Collider>().enabled = false;
            rb.isKinematic = true;
            GameObject[] fruits = GameObject.FindGameObjectsWithTag("Fruits");

            // Call Exploded() on all fruits
            foreach (GameObject fruit in fruits)
            {
                Fruits fruitScript = fruit.GetComponent<Fruits>();
                fruitScript.Exploded();
            }
        }
        if(other.CompareTag("Finish"))
        {
            Destroy(gameObject);
        }
    }

    void RestartLvl()
    {
        SceneManager.LoadScene("Lvl2");
    }
}
