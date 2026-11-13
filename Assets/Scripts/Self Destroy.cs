//using UnityEngine;

//public class SelfDestroy : MonoBehaviour
//{


//    private void OnCollisionEnter(Collision collision)
//    {
//        Destroy(gameObject);
//    }
//}



using UnityEngine;

public class SelfDestroy : MonoBehaviour
{
    private bool isDestroyed = false;

    private void OnCollisionEnter(Collision collision)
    {
        DestroySelf();
    }

    private void OnTriggerEnter(Collider other)
    {
        DestroySelf();
    }

    private void DestroySelf()
    {
        if (isDestroyed)
            return;

        isDestroyed = true;
        Destroy(gameObject);
    }
}
