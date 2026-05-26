using UnityEngine;

public class FruitSlash : MonoBehaviour
{
    ParticleSystem ps;
    void Start()
    {
        ps = GetComponent<ParticleSystem>();
        //ps.startColor = Color.white;

        var main = ps.main;
        main.startColor = new Color(Random.Range(0f,1f), Random.Range(0f, 1f), Random.Range(0f, 1f));
        print(main.startColor);
    }

    
    void Update()
    {
        
    }
}
