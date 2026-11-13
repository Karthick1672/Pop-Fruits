//using UnityEngine;
//using UnityEngine.SceneManagement;

//public class Firework : MonoBehaviour
//{
//    public GameObject firework;
//    private float randpos = 0, randtime = 0;
//    Vector3 pos;
//    void Start()
//    {
//        randtime = Random.Range(5, 9);
//        randpos = Random.Range(-1, 1);
//        pos.x = randpos;
//        Invoke("GenerateFirework", randtime);

//        if(gameObject.name.Contains("FireWork1"))
//        {
//            randtime = Random.Range(1, 4);
//            randpos = Random.Range(-1, 1);
//            pos.x = randpos;
//            Invoke("GenerateFirework1", randtime);
//        }
//    }



//    // for Lvl1
//    void GenerateFirework()
//    {
//        randpos = Random.Range(-1f, 1f);
//        randpos = Random.Range(-1, 1);
//        pos.x = randpos;
//        pos.y = transform.position.y;
//        Instantiate(firework,pos,Quaternion.identity);
//        randtime = Random.Range(5, 9);
//        Invoke("GenerateFirework", randtime);
//    }


//    // for Lvl2
//    void GenerateFirework1()
//    {
//        randpos = Random.Range(-1f, 1f);
//        randpos = Random.Range(-1, 1);
//        pos.x = randpos;
//        pos.y = transform.position.y;
//        Instantiate(firework, pos, Quaternion.identity);
//        randtime = Random.Range(1, 4);
//        Invoke("GenerateFirework", randtime);
//    }


//}

using UnityEngine;

public class Firework : MonoBehaviour
{
    public GameObject firework;

    private float randtime;
    private float randpos;

    private bool isLevel2;

    void Start()
    {
        // Identify the Level 2 firework object.
        isLevel2 = gameObject.name.Contains("FireWork1");

        if (isLevel2)
        {
            randtime = Random.Range(1f, 4f);
            Invoke(nameof(GenerateFirework1), randtime);
        }
        else
        {
            randtime = Random.Range(5f, 9f);
            Invoke(nameof(GenerateFirework), randtime);
        }
    }

    // Level 1 fireworks
    void GenerateFirework()
    {
        CreateFirework();

        randtime = Random.Range(5f, 9f);
        Invoke(nameof(GenerateFirework), randtime);
    }

    // Level 2 fireworks
    void GenerateFirework1()
    {
        CreateFirework();

        randtime = Random.Range(1f, 4f);
        Invoke(nameof(GenerateFirework1), randtime);
    }

    // Create fireworks at a random horizontal position.
    void CreateFirework()
    {
        if (firework == null)
        {
            Debug.LogWarning("Firework prefab is missing!", this);
            return;
        }

        randpos = Random.Range(-1f, 1f);

        Vector3 pos = new Vector3(
            randpos,
            transform.position.y,
            transform.position.z
        );

        Instantiate(firework, pos, Quaternion.identity);
    }

    private void OnDisable()
    {
        CancelInvoke();
    }
}
