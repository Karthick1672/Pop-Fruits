//using UnityEngine;

//public class Generator : MonoBehaviour
//{
//    public GameObject Apple;
//    public GameObject Banana;
//    public GameObject Orange;
//    public GameObject Strawberry;
//    public GameObject Watermelon;
//    public GameObject Bomb;
//    private float rand = 0, randtime = 0;
//    private int randFruit = 0;

//    Vector3 pos;
//    void Start()
//    {
//        randtime = Random.Range(0f, 5f);
//        Invoke("FruitGenerator", randtime);
//        pos = transform.position;
//    }

//    void FruitGenerator()
//    {
//        if (randFruit == 0) 
//        {
//            Instantiate(Apple, pos, Quaternion.identity);
//        }
//        else if(randFruit == 1)
//        {
//            Instantiate(Orange, pos, Quaternion.identity);
//        }
//        else if (randFruit == 2)
//        {
//            Instantiate(Strawberry, pos, Quaternion.identity);
//        }
//        else if (randFruit == 3)
//        {
//            Instantiate(Watermelon, pos, Quaternion.identity);
//        }
//        else if (randFruit == 4)
//        {
//            Instantiate(Banana, pos, Quaternion.identity);
//        }
//        else
//        {
//            Instantiate(Bomb, pos, Quaternion.identity);
//        }

//        randtime = Random.Range(0f, 5f);
//        rand = Random.Range(-1.7f, 1.7f);
//        randFruit = Random.Range(0, 6);
//        pos.x = rand;
//        Invoke("FruitGenerator", randtime);
//    }


//}



using UnityEngine;

public class Generator : MonoBehaviour
{
    [Header("Fruit Prefabs")]
    public GameObject Apple;
    public GameObject Banana;
    public GameObject Orange;
    public GameObject Strawberry;
    public GameObject Watermelon;

    [Header("Bomb Prefab")]
    public GameObject Bomb;

    [Header("Spawn Settings")]
    [SerializeField] private float minSpawnDelay = 0f;
    [SerializeField] private float maxSpawnDelay = 5f;
    [SerializeField] private float minSpawnX = -1.7f;
    [SerializeField] private float maxSpawnX = 1.7f;

    private Vector3 spawnPosition;
    private bool isSpawning = false;

    void Start()
    {
        spawnPosition = transform.position;

        // Start spawning after a random delay.
        ScheduleNextSpawn();
    }

    void FruitGenerator()
    {
        if (!isSpawning)
            return;

        // Random horizontal spawn position.
        spawnPosition.x = Random.Range(minSpawnX, maxSpawnX);

        // Select a random fruit or bomb.
        int randFruit = Random.Range(0, 6);

        GameObject selectedPrefab = null;

        switch (randFruit)
        {
            case 0:
                selectedPrefab = Apple;
                break;

            case 1:
                selectedPrefab = Orange;
                break;

            case 2:
                selectedPrefab = Strawberry;
                break;

            case 3:
                selectedPrefab = Watermelon;
                break;

            case 4:
                selectedPrefab = Banana;
                break;

            case 5:
                selectedPrefab = Bomb;
                break;
        }

        // Spawn selected object.
        if (selectedPrefab != null)
        {
            Instantiate(
                selectedPrefab,
                spawnPosition,
                Quaternion.identity
            );
        }
        else
        {
            Debug.LogWarning(
                "Generator: Missing prefab for selection " + randFruit,
                this
            );
        }

        // Schedule the next spawn.
        ScheduleNextSpawn();
    }

    private void ScheduleNextSpawn()
    {
        if (!isSpawning)
            return;

        float randtime = Random.Range(
            minSpawnDelay,
            maxSpawnDelay
        );

        Invoke(nameof(FruitGenerator), randtime);
    }

    private void OnEnable()
    {
        isSpawning = true;
    }

    private void OnDisable()
    {
        isSpawning = false;
        CancelInvoke();
    }
}
