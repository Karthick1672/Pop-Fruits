//using UnityEngine;
//using UnityEngine.SceneManagement;


//public class Bomb : MonoBehaviour
//{

//    Rigidbody rb;
//    float SpinSpeed = 10f;
//    public GameObject Explosion;
//    public AudioSource MeduimExplosion;
//    void Start()
//    {
//        rb = GetComponent<Rigidbody>();

//        Vector3 randomSpinSpeed = new Vector3(
//            Random.Range(-SpinSpeed, SpinSpeed),
//            Random.Range(-SpinSpeed, SpinSpeed),
//            Random.Range(-SpinSpeed, SpinSpeed)
//        );
//        rb.AddTorque(randomSpinSpeed);

//    }

//    private void OnTriggerEnter(Collider other)
//    {
//        if(other.CompareTag("Hit"))
//        {
//            Instantiate(Explosion, transform.position, Quaternion.identity);
//            AudioSource.PlayClipAtPoint(MeduimExplosion.clip, transform.position);
//            Invoke(nameof(RestartLvl), 1f);

//            GetComponent<MeshRenderer>().enabled = false;
//            GetComponent<Collider>().enabled = false;
//            rb.isKinematic = true;
//            GameObject[] fruits = GameObject.FindGameObjectsWithTag("Fruits");

//            // Call Exploded() on all fruits
//            foreach (GameObject fruit in fruits)
//            {
//                Fruits fruitScript = fruit.GetComponent<Fruits>();
//                fruitScript.Exploded();
//            }
//        }
//        if(other.CompareTag("Finish"))
//        {
//            Destroy(gameObject);
//        }
//    }

//    void RestartLvl()
//    {
//        SceneManager.LoadScene("Lvl2");
//    }
//}



using UnityEngine;
using UnityEngine.SceneManagement;

public class Bomb : MonoBehaviour
{
    private Rigidbody rb;
    private MeshRenderer meshRenderer;
    private Collider bombCollider;

    private float SpinSpeed = 10f;
    private bool hasExploded = false;
    private string currentSceneName;

    public GameObject Explosion;
    public AudioSource MeduimExplosion;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        meshRenderer = GetComponent<MeshRenderer>();
        bombCollider = GetComponent<Collider>();

        // Remember the level in which this bomb was created.
        currentSceneName = SceneManager.GetActiveScene().name;

        // Random bomb rotation.
        if (rb != null)
        {
            Vector3 randomSpinSpeed = new Vector3(
                Random.Range(-SpinSpeed, SpinSpeed),
                Random.Range(-SpinSpeed, SpinSpeed),
                Random.Range(-SpinSpeed, SpinSpeed)
            );

            rb.AddTorque(randomSpinSpeed);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasExploded)
            return;

        // Destroy bomb when it reaches Finish.
        if (other.CompareTag("Finish"))
        {
            Destroy(gameObject);
            return;
        }

        // Check collision with Hit.
        if (!other.CompareTag("Hit"))
            return;

        hasExploded = true;

        // Explosion effect.
        if (Explosion != null)
        {
            Instantiate(Explosion, transform.position, Quaternion.identity);
        }

        // Explosion sound.
        if (MeduimExplosion != null && MeduimExplosion.clip != null)
        {
            AudioSource.PlayClipAtPoint(
                MeduimExplosion.clip,
                transform.position
            );
        }

        // Hide the bomb.
        if (meshRenderer != null)
        {
            meshRenderer.enabled = false;
        }

        if (bombCollider != null)
        {
            bombCollider.enabled = false;
        }

        // Stop bomb physics.
        if (rb != null)
        {
            rb.isKinematic = true;
        }

        // Explode all remaining fruits.
        GameObject[] fruits = GameObject.FindGameObjectsWithTag("Fruits");

        foreach (GameObject fruit in fruits)
        {
            if (fruit == null)
                continue;

            Fruits fruitScript = fruit.GetComponent<Fruits>();

            if (fruitScript != null)
            {
                fruitScript.Exploded();
            }
        }

        // Restart current level after explosion.
        Invoke(nameof(RestartLvl), 1f);
    }

    void RestartLvl()
    {
        //SceneManager.LoadScene(currentSceneName);
        SceneManager.LoadScene("Lvl2");
    }
}
