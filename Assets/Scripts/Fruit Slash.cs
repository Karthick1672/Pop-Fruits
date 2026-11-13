//using UnityEngine;

//public class FruitSlash : MonoBehaviour
//{
//    ParticleSystem ps;
//    void Start()
//    {
//        ps = GetComponent<ParticleSystem>();
//        //ps.startColor = Color.white;

//        var main = ps.main;
//        main.startColor = new Color(Random.Range(0f,1f), Random.Range(0f, 1f), Random.Range(0f, 1f));
//        print(main.startColor);
//    }


//    void Update()
//    {

//    }
//}


using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class FruitSlash : MonoBehaviour
{
    private ParticleSystem ps;

    void Start()
    {
        ps = GetComponent<ParticleSystem>();

        // Generate a random color.
        Color randomColor = Random.ColorHSV(
            0f, 1f,
            0.7f, 1f,
            0.8f, 1f
        );

        // Apply random color to particles.
        var main = ps.main;
        main.startColor = randomColor;
    }
}
