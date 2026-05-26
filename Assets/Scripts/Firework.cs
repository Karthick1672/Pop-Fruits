using UnityEngine;
using UnityEngine.SceneManagement;

public class Firework : MonoBehaviour
{
    public GameObject firework;
    private float randpos = 0, randtime = 0;
    Vector3 pos;
    void Start()
    {
        randtime = Random.Range(5, 9);
        randpos = Random.Range(-1, 1);
        pos.x = randpos;
        Invoke("GenerateFirework", randtime);

        if(gameObject.name.Contains("FireWork1"))
        {
            randtime = Random.Range(1, 4);
            randpos = Random.Range(-1, 1);
            pos.x = randpos;
            Invoke("GenerateFirework1", randtime);
        }
    }

    

    // for Lvl1
    void GenerateFirework()
    {
        randpos = Random.Range(-1f, 1f);
        randpos = Random.Range(-1, 1);
        pos.x = randpos;
        pos.y = transform.position.y;
        Instantiate(firework,pos,Quaternion.identity);
        randtime = Random.Range(5, 9);
        Invoke("GenerateFirework", randtime);
    }


    // for Lvl2
    void GenerateFirework1()
    {
        randpos = Random.Range(-1f, 1f);
        randpos = Random.Range(-1, 1);
        pos.x = randpos;
        pos.y = transform.position.y;
        Instantiate(firework, pos, Quaternion.identity);
        randtime = Random.Range(1, 4);
        Invoke("GenerateFirework", randtime);
    }

    
}
