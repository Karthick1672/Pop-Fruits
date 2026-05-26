using UnityEngine;

public class SelfDestroy : MonoBehaviour
{
    

    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}
