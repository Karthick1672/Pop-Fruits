using UnityEngine;
using UnityEngine.SceneManagement;

public class Hit : MonoBehaviour
{
    public GameObject HitEffect;

    public GameObject Heart1;
    public GameObject Heart2;
    public GameObject Heart3;


    public GameObject Lose;

    int count = 0,c1=0,c2=0,c3=0;

    void Start()
    {
        Heart1.GetComponent<Animator>().enabled = false;
        Heart2.GetComponent<Animator>().enabled = false;
        Heart3.GetComponent<Animator>().enabled = false;
        Invoke("H1", .1f);
        Invoke("H2", .2f);
        Invoke("H3", .3f);
    }

    void H1()
    {
        Heart1.GetComponent<Animator>().enabled = true;
    }

    void H2()
    {
        Heart2.GetComponent<Animator>().enabled = true;
    }

    void H3()
    {
        Heart3.GetComponent<Animator>().enabled = true;
    }

    void Update()
    {
        if(Input.touchCount > 0)
        {
            
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                Vector3 pos = Camera.main.ScreenToWorldPoint(touch.position);

                pos.z = 0f;
                Instantiate(HitEffect, pos, Quaternion.identity);
            }
                
        }

        if(count == 3 && c3 == 0)
        {
            Instantiate(Lose,Heart3.transform.position, Quaternion.identity);
            Heart3.SetActive(false);
            c3 = 1;
        }
        else if (count == 2 && c2 == 0)
        {
            Instantiate(Lose, Heart2.transform.position, Quaternion.identity);
            Heart2.SetActive(false);
            c2 = 1;
        }
        else if (count == 1 && c1 == 0)
        {
            Instantiate(Lose, Heart1.transform.position, Quaternion.identity);
            Heart1.SetActive(false);
            c1 = 1;
        }
        else if (count >= 4)
        {
            SceneManager.LoadScene("Lvl2");
        }
    }


    //private void OnCollisionEnter(Collision collision)
    //{
    //    if (collision.transform.tag == "Fruits")
    //    {
    //        count++;
    //    }

    //    if (collision.transform.tag == "Bomb")
    //    {
            
    //    }
    //}

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Fruits"))
        {
            count++;
        }

        if (other.CompareTag("Bomb"))
        {

        }
    }
}
