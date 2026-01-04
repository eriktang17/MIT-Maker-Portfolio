using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


// Make sure this runs AFTER most other scripts (like camera follow / Cinemachine)
[DefaultExecutionOrder(1000)]
public class ParallaxBySortingOrderSimple : MonoBehaviour
{
    private class ParallaxObject
    {
        public Transform transform;
        public float strength;      // how much it reacts to camera movement
        public Vector3 basePosition;
    }

    private List<ParallaxObject> objects = new List<ParallaxObject>();
    private Vector3 startCamPos;


    void OnEnable()
    {
        // Subscribe to scene load events
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        // For the first scene
        startCamPos = transform.position;
        BuildParallaxList();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // When a new scene is loaded, rebuild the list
        startCamPos = transform.position;
        BuildParallaxList();
    }

    void BuildParallaxList()
    {
        objects.Clear();

        // Grab every SpriteRenderer in the scene (parents + children)
        SpriteRenderer[] allSprites = FindObjectsOfType<SpriteRenderer>(true);

        foreach (var sr in allSprites)
        {
            int order = sr.sortingOrder;
            float strength = GetStrengthFromOrder(order);

            // Main layer (no parallax) => skip
            if (Mathf.Approximately(strength, 0f))
                continue;

            objects.Add(new ParallaxObject
            {
                transform = sr.transform,
                strength = strength,
                basePosition = sr.transform.position
            });
        }
    }

    // Your rules:
    // - values between -10, 10 = main layer (no parallax)
    // - 10 to 20        = foreground (moves a bit faster)
    // - -20 to -10      = background (slow)
    // - less than -20   = far background (very slow)
    float GetStrengthFromOrder(int order)
    {
        if (order <= -40)
            return 1.0f;
        if (order <= -30)
            return 0.7f;   // background
        if (order <= -20)
            return 0.4f;   // background
        if (order <= -10)
            return 0.1f;    // close background
        if (order < 10)
            return 0f;      // main layer (no parallax)
        else
            return -0.1f;    // foreground (slightly faster)

        // outside your ranges → treat as normal world (no parallax)
        return 0f;
    }

    void LateUpdate()
    {
        // How far the camera has moved from its original position
        Vector3 camDelta = transform.position;

        foreach (var obj in objects)
        {
            if (obj.transform == null) continue;

            // Stable position: original position + camera offset * strength
            Vector3 newPos = obj.basePosition + new Vector3(
                (camDelta.x - obj.basePosition.x) * obj.strength,
                (camDelta.y - obj.basePosition.y) * obj.strength,
                0f
            );

            obj.transform.position = newPos;
        }
    }
}
