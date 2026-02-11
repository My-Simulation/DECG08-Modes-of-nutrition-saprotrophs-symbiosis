using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAt : MonoBehaviour
{
    private Transform mainCamera;
    public bool isArrow;
    public bool isInverse;
    public bool isRightInverse;
    public bool isLabel;
    public float oscillationAmplitude = 1f;
    public float oscillationSpeed = 5f;
    private float initialXPosition;

    // New variables for size control
    public bool maintainConstantSize = false;    // Toggle for constant size feature
    public float referenceDistance = 5f;         // Reference distance for scaling
    public float minDistance = 2f;              // Minimum distance before dynamic scaling
    private Vector3 initialScale;                // Store original scale

    public float scaleFactorValue = 0.25f;

    void Start()
    {
        mainCamera = Camera.main?.transform;
        initialXPosition = transform.localPosition.x;
        initialScale = transform.localScale;     // Store the initial scale
    }

    void Update()
    {
        if (mainCamera == null) return;

        // Handle rotation based on existing conditions
        if (isLabel)
        {
            Vector3 lookPos = new Vector3(mainCamera.position.x, transform.position.y, mainCamera.position.z);
            transform.LookAt(lookPos);
        }
        else if (!isInverse)
        {
            transform.LookAt(mainCamera);
            transform.rotation = Quaternion.LookRotation(-1 * mainCamera.forward);
        }
        else
        {
            Vector3 direction = transform.position - mainCamera.position;
            transform.rotation = Quaternion.LookRotation(-1 * mainCamera.forward);
        }

        // Handle scale based on distance
        if (maintainConstantSize)
        {
            float distance = Vector3.Distance(transform.position, mainCamera.position);

            // If beyond minimum distance, maintain constant apparent size
            if (distance > minDistance)
            {
                float scaleFactor = distance / referenceDistance;
                transform.localScale = initialScale * scaleFactor * scaleFactorValue;
            }
            // If within minimum distance, scale dynamically down to initial size
            else
            {
                float t = (distance - minDistance) / (referenceDistance - minDistance);
                float scaleFactor = Mathf.Lerp(1f, referenceDistance / minDistance, t);
                transform.localScale = initialScale * scaleFactor * scaleFactorValue;
            }
        }
        else
        {
            // Reset to initial scale when feature is disabled
            transform.localScale = initialScale;
        }

        // Oscillation effect for arrows (applied after scaling)
        if (isArrow)
        {
            float oscillation = Mathf.Sin(Time.time * oscillationSpeed) * oscillationAmplitude;
            transform.localPosition = new Vector3(initialXPosition + oscillation, transform.localPosition.y, transform.localPosition.z);
        }
    }
}