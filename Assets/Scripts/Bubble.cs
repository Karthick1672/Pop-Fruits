using UnityEngine;

public class Bubble : MonoBehaviour
{
    Transform trans;
    float speed = 2.5f;
    float BubblePosiion = 0f;
    int r = 0, l = 1;
    void Start()
    {
        trans = GetComponent<Transform>();
        BubblePosiion = trans.position.x;
    }

    // Update is called once per frame
    void Update()
    {
        if(trans.position.x <= (BubblePosiion - 2.5f))
        {
            r = 1;
            l = 0;
        }
        if(trans.position.x >= (BubblePosiion + 2.5f))
        {
            r = 0;
            l = 1;
        }
        if (l == 1)
        {
            trans.Translate(Vector2.left * speed * Time.deltaTime, 0f);
        }
        if (r == 1)
        {
            trans.Translate(Vector2.right * speed * Time.deltaTime, 0f);
        }
    }

    
}
