using UnityEngine;

public class Generator : MonoBehaviour
{
    public GameObject Apple;
    public GameObject Banana;
    public GameObject Orange;
    public GameObject Strawberry;
    public GameObject Watermelon;
    public GameObject Bomb;
    private float rand = 0, randtime = 0;
    private int randFruit = 0;

    Vector3 pos;
    void Start()
    {
        randtime = Random.Range(0f, 5f);
        Invoke("FruitGenerator", randtime);
        pos = transform.position;
    }

    void FruitGenerator()
    {
        if (randFruit == 0) 
        {
            Instantiate(Apple, pos, Quaternion.identity);
        }
        else if(randFruit == 1)
        {
            Instantiate(Orange, pos, Quaternion.identity);
        }
        else if (randFruit == 2)
        {
            Instantiate(Strawberry, pos, Quaternion.identity);
        }
        else if (randFruit == 3)
        {
            Instantiate(Watermelon, pos, Quaternion.identity);
        }
        else if (randFruit == 4)
        {
            Instantiate(Banana, pos, Quaternion.identity);
        }
        else
        {
            Instantiate(Bomb, pos, Quaternion.identity);
        }
        
        randtime = Random.Range(0f, 5f);
        rand = Random.Range(-1.7f, 1.7f);
        randFruit = Random.Range(0, 6);
        pos.x = rand;
        Invoke("FruitGenerator", randtime);
    }

    
}
