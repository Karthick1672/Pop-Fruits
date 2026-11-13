
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Hit : MonoBehaviour
{
    [Header("Hit Effect")]
    public GameObject HitEffect;

    [Header("Hearts")]
    public GameObject Heart1;
    public GameObject Heart2;
    public GameObject Heart3;

    [Header("Lose Effect")]
    public GameObject Lose;

    private int count = 0;

    private bool sceneChanging = false;

    private HashSet<int> countedFruits = new HashSet<int>();

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;

        DisableHeartAnimation(Heart1);
        DisableHeartAnimation(Heart2);
        DisableHeartAnimation(Heart3);

        Invoke(nameof(H1), 0.1f);
        Invoke(nameof(H2), 0.2f);
        Invoke(nameof(H3), 0.3f);
    }

    // Enable heart animations.
    void H1()
    {
        EnableHeartAnimation(Heart1);
    }

    void H2()
    {
        EnableHeartAnimation(Heart2);
    }

    void H3()
    {
        EnableHeartAnimation(Heart3);
    }

    void Update()
    {
        if (sceneChanging)
            return;

        HandleInput();
    }

    // Mouse and touch input.
    private void HandleInput()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                CreateHitEffect(touch.position);
            }
        }
        else if (Input.GetMouseButtonDown(0))
        {
            CreateHitEffect(Input.mousePosition);
        }
    }

    // Create hit effect.
    private void CreateHitEffect(Vector3 screenPosition)
    {
        if (HitEffect == null)
            return;

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera == null)
            return;

        Ray ray = mainCamera.ScreenPointToRay(screenPosition);

        Plane hitPlane = new Plane(
            Vector3.forward,
            Vector3.zero
        );

        if (hitPlane.Raycast(ray, out float distance))
        {
            Vector3 worldPosition = ray.GetPoint(distance);

            Instantiate(
                HitEffect,
                worldPosition,
                Quaternion.identity
            );
        }
    }

    // Count missed fruits.
    private void OnTriggerEnter(Collider other)
    {
        if (sceneChanging)
            return;

        // Find Fruits component on this object or its parent.
        Fruits fruit = other.GetComponentInParent<Fruits>();

        // Accept tagged fruits even if the component is missing.
        if (fruit == null && !other.CompareTag("Fruits"))
            return;

        // Identify the actual fruit, not its individual collider.
        GameObject fruitObject = fruit != null
            ? fruit.gameObject
            : other.gameObject;

        int fruitID = fruitObject.GetInstanceID();

        // Prevent the same fruit being counted twice.
        if (!countedFruits.Add(fruitID))
            return;

        count++;

        Debug.Log("Missed Fruits: " + count);

        UpdateHearts();

        // Game over after four missed fruits.
        if (count >= 4)
        {
            GameOver();
        }
    }

    // Update hearts immediately.
    private void UpdateHearts()
    {
        switch (count)
        {
            case 1:
                ShowLoseEffect(Heart1);
                break;

            case 2:
                ShowLoseEffect(Heart2);
                break;

            case 3:
                ShowLoseEffect(Heart3);
                break;
        }
    }

    // Show lose effect and hide heart.
    private void ShowLoseEffect(GameObject heart)
    {
        if (heart == null)
            return;

        if (Lose != null)
        {
            Instantiate(
                Lose,
                heart.transform.position,
                Quaternion.identity
            );
        }

        heart.SetActive(false);
    }

    // Game over.
    private void GameOver()
    {
        if (sceneChanging)
            return;

        sceneChanging = true;

        //Debug.Log("GAME OVER - Loading Lvl2");

        CancelInvoke();

        SceneManager.LoadScene("Lvl2");
    }

    // Disable heart animation.
    private void DisableHeartAnimation(GameObject heart)
    {
        if (heart == null)
            return;

        Animator animator = heart.GetComponent<Animator>();

        if (animator != null)
            animator.enabled = false;
    }

    // Enable heart animation.
    private void EnableHeartAnimation(GameObject heart)
    {
        if (heart == null)
            return;

        Animator animator = heart.GetComponent<Animator>();

        if (animator != null)
            animator.enabled = true;
    }

    private void OnDisable()
    {
        CancelInvoke();
    }
}
