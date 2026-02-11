using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class BubbleParticleController : MonoBehaviour
{
    public GameObject bubblePrefab;          // The bubble particle prefab
    public GameObject particleSystemPrefab;  // Particle system prefab to spawn at middle point
    public Transform target;                 // Center target GameObject
    public float sphereRadius = 2f;          // Radius of spawning circle
    public float minSpeed = 0.5f;            // Minimum speed range
    public float maxSpeed = 1f;              // Maximum speed range
    public int bubbleCount = 15;             // Number of bubbles (pool size)
    public float minChangeDistance = 2f;     // Minimum distance for particle change
    public float maxChangeDistance = 4f;     // Maximum distance for particle change
    public float bubbleLifetime = 2f;        // Lifetime of each bubble in seconds

    private GameObject[] bubbles;            // Array to hold bubble objects
    private float[] speeds;                  // Speeds for each bubble
    private Vector3[] directions;            // Directions for each bubble
    private bool[] hasChanged;               // Tracks if bubble has changed
    private Material[] materials;            // Materials for each bubble
    private float[] changeDistances;         // Individual change distances
    private float[] timers;                  // Timers for each bubble's lifetime
    private float fixedX;                    // Constant X position
    private GameObject bubbleParent;         // Parent GameObject for bubbles
    public Material blueMaterial;            // Blue material for bubbles
    public Material yellowMaterial;          // Yellow material for bubbles

    private void OnEnable()
    {
        if (timers != null)
        {
            for (int i = 0; i < bubbleCount; i++)
            {
                timers[i] = 0;
            }
        }
    }

    public void StartBubbleAnimations()
    {
        bubbleParent = new GameObject("BubbleParent");
        
        bubbles = new GameObject[bubbleCount];
        speeds = new float[bubbleCount];
        directions = new Vector3[bubbleCount];
        hasChanged = new bool[bubbleCount];
        materials = new Material[bubbleCount];
        changeDistances = new float[bubbleCount];
        timers = new float[bubbleCount];

        fixedX = target.position.x;

        for (int i = 0; i < bubbleCount; i++)
        {
            bubbles[i] = Instantiate(bubblePrefab, Vector3.zero, Quaternion.identity, bubbleParent.transform);
            Renderer renderer = bubbles[i].GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material = new Material(yellowMaterial);
                materials[i] = renderer.material;
            }
            InitializeBubble(i);
            timers[i] = Random.Range(0f, bubbleLifetime);
        }
    }

    void Update()
    {
        for (int i = 0; i < bubbleCount; i++)
        {
            if (bubbles[i] != null)
            {
                Vector3 newPosition = bubbles[i].transform.position + (directions[i] * speeds[i] * Time.deltaTime);
                newPosition.x = fixedX;
                bubbles[i].transform.position = newPosition;

                Vector2 bubblePosYZ = new Vector2(bubbles[i].transform.position.y, bubbles[i].transform.position.z);
                Vector2 targetPosYZ = new Vector2(target.position.y, target.position.z);
                float distanceToTarget = Vector2.Distance(bubblePosYZ, targetPosYZ);

                // Only change when bubble reaches its specific change distance
                if (distanceToTarget <= changeDistances[i] && !hasChanged[i])
                {
                    HandleBubbleChange(i);
                    hasChanged[i] = true;
                }

                timers[i] += Time.deltaTime;
                if (timers[i] >= bubbleLifetime)
                {
                    InitializeBubble(i);
                    timers[i] = 0;
                }
            }
        }
    }

    void InitializeBubble(int i)
    {
        // Ensure spawn position is outside maxChangeDistance
        Vector2 randomPos2D = Random.insideUnitCircle.normalized * (sphereRadius + maxChangeDistance);
        Vector3 randomPos = new Vector3(
            fixedX,
            target.position.y + randomPos2D.x,
            target.position.z + randomPos2D.y
        );
        
        bubbles[i].transform.position = randomPos;
        speeds[i] = Random.Range(minSpeed, maxSpeed);
        changeDistances[i] = Random.Range(minChangeDistance, maxChangeDistance);
        
        Vector3 direction = target.position - randomPos;
        directions[i] = new Vector3(0, direction.y, direction.z).normalized;
        hasChanged[i] = false;
        
        Renderer renderer = bubbles[i].GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material = new Material(yellowMaterial);
            materials[i] = renderer.material;
        }
    }

    void HandleBubbleChange(int index)
    {
        Renderer renderer = bubbles[index].GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material = new Material(blueMaterial);
            materials[index] = renderer.material;
        }

        Vector2 deviation2D = Random.insideUnitCircle * 2f;
        Vector3 deviation = new Vector3(0, deviation2D.x, deviation2D.y);
        directions[index] = (directions[index] + deviation).normalized;

        if (particleSystemPrefab != null)
        {
            GameObject particleSystemInstance = Instantiate(
                particleSystemPrefab,
                bubbles[index].transform.position,
                Quaternion.identity,
                bubbleParent.transform
            );
            Destroy(particleSystemInstance, 0.5f);
        }
    }

    public void DestroyAllBubbles()
    {
        if (bubbleParent != null)
        {
            Destroy(bubbleParent);
        }
    }
}