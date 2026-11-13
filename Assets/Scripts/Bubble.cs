//using UnityEngine;

//public class Bubble : MonoBehaviour
//{
//    Transform trans;
//    float speed = 2.5f;
//    float BubblePosiion = 0f;
//    int r = 0, l = 1;
//    void Start()
//    {
//        trans = GetComponent<Transform>();
//        BubblePosiion = trans.position.x;
//    }

//    // Update is called once per frame
//    void Update()
//    {
//        if(trans.position.x <= (BubblePosiion - 2.5f))
//        {
//            r = 1;
//            l = 0;
//        }
//        if(trans.position.x >= (BubblePosiion + 2.5f))
//        {
//            r = 0;
//            l = 1;
//        }
//        if (l == 1)
//        {
//            trans.Translate(Vector2.left * speed * Time.deltaTime, 0f);
//        }
//        if (r == 1)
//        {
//            trans.Translate(Vector2.right * speed * Time.deltaTime, 0f);
//        }
//    }


//}

using UnityEngine;

public class Bubble : MonoBehaviour
{
    [SerializeField] private float speed = 2.5f;
    [SerializeField] private float movementRange = 2.5f;

    private float startingPosition;
    private int direction = -1;

    void Start()
    {
        startingPosition = transform.position.x;
    }

    void Update()
    {
        float leftLimit = startingPosition - movementRange;
        float rightLimit = startingPosition + movementRange;

        float newX = transform.position.x + direction * speed * Time.deltaTime;

        // Reverse direction at boundaries.
        if (newX <= leftLimit)
        {
            newX = leftLimit;
            direction = 1;
        }
        else if (newX >= rightLimit)
        {
            newX = rightLimit;
            direction = -1;
        }

        transform.position = new Vector3(
            newX,
            transform.position.y,
            transform.position.z
        );
    }
}
