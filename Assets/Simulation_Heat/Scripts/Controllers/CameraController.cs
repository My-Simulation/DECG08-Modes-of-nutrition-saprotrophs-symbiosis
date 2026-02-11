using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CameraController : MonoBehaviour
{
    [Header("Singleton")]
    [Tooltip("Static reference to the single instance of this script for global access.")]
    public static CameraController instance;

    private void Awake()
    {
        instance = this;
    }

    [Header("Camera Targets")]
    [Tooltip("The parent object the camera orbits around when not focused on a child.")]
    public Transform model;

    [Tooltip("The current child object the camera is focusing on (nullable).")]
    public Transform focusedObject;

    [Header("Rotation Settings")]
    [Tooltip("Speed of camera rotation based on mouse input.")]
    public float rotationSpeed = 10f;

    [Header("Zoom Settings")]
    [Tooltip("Speed of camera zoom based on scroll wheel input.")]
    public float zoomSpeed = 5f;

    [Tooltip("Distance to maintain from a focused object during focus transition and rotation.")]
    public float focusDistance = 2f;

    [Tooltip("Minimum allowed distance from the target (model or focused object).")]
    public float minDistance = 1f;

    [Tooltip("Maximum allowed distance from the target (model or focused object).")]
    public float maxDistance = 20f;

    [Tooltip("Current distance from the target, constrained between minDistance and maxDistance.")]
    public float currentDistance = 20f;

    [Header("Look-At Settings")]
    [Tooltip("Height offset above the model to look at when not focused.")]
    public float lookAtHeight = 1f;

    [Tooltip("Height offset above the focused object to look at when focused.")]
    public float focusedLookAtHeight = 1f;

    [Header("Focus Settings")]
    [Tooltip("Default elevation angle (in degrees) from the equator when focusing on a child object.")]
    public float defaultFocusAngle = 45f;

    [Tooltip("Default elevation angle (in degrees) from the equator when resetting focus to the model (unused if resetPosition is used).")]
    public float defaultResetFocusAngle = 45f;

    [Header("Smoothing")]
    [Tooltip("Speed of interpolation for smooth position and rotation transitions.")]
    public float smoothSpeed = 10f;

    [Header("Camera State")]
    [Tooltip("Offset vector from the target to the camera position, normalized to maintain distance.")]
    private Vector3 offset;

    [Tooltip("Flag indicating if the camera is transitioning to focus on a child object.")]
    public bool isFocusing = false;

    [Tooltip("Flag indicating if the camera is transitioning back to the reset position.")]
    public bool isResetting = false;

    [Tooltip("Default position to reset the camera to when unfocused, set at Start.")]
    private Vector3 resetPosition;

    [Tooltip("Default rotation to reset the camera to when unfocused, set at Start.")]
    private Quaternion resetRotation;

    [Tooltip("Target position for smooth camera movement.")]
    private Vector3 targetPosition;

    [Tooltip("Target rotation for smooth camera rotation.")]
    private Quaternion targetRotation;

    [Tooltip("Timer to ensure reset transition completes.")]
    private float resetTimer;

    [Header("Object Scaling")]
    [Tooltip("Scale factor applied to the focused object.")]
    [SerializeField] float FocusedScaleFactor;

    [Tooltip("Scale factor applied to unfocused objects.")]
    [SerializeField] float UnfocusedScaleFactor;

    [Header("Testing Mode")]
    [Tooltip("Enables testing mode to adjust game speed.")]
    public bool IsTesting;

    [Tooltip("Multiplier for Time.timeScale when in testing mode.")]
    public float SpeedFactor;

    [Header("Special Object Camera Settings")]
    public string peaPlantTag = "PeaPlant"; // Tag for pea plant objects
    public Vector3 peaPlantCameraPosition; // Specific position for pea plant
    public Vector3 peaPlantCameraRotation; // Specific rotation for pea plant (Euler)
    private bool isPeaPlantFocused = false; // Track pea plant focus

    public string rootNoduleTag = "RootNodule"; // Tag for root nodule objects
    public Vector3 rootNoduleCameraPosition; // Specific position for root nodule
    public Vector3 rootNoduleCameraRotation; // Specific rotation for root nodule (Euler)
    private bool isRootNoduleFocused = false; // Track root nodule focus

    public string rhizobiumTag = "RhizobiumBacteria"; // Tag for rhizobium bacteria objects
    public Vector3 rhizobiumCameraPosition; // Specific position for rhizobium bacteria
    public Vector3 rhizobiumCameraRotation; // Specific rotation for rhizobium bacteria (Euler)
    private bool isRhizobiumFocused = false; // Track rhizobium bacteria focus

    public bool isActivity = false;
    void Start()
    {
        if (IsTesting)
        {
            Time.timeScale *= SpeedFactor;
        }
        resetPosition = transform.position;
        resetRotation = transform.rotation;
        currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
        offset = (transform.position - model.position).normalized * currentDistance;
        targetPosition = transform.position; // Start at current position to avoid initial jump
        targetRotation = transform.rotation; // Start at current rotation
        isFocusing = false;
        isResetting = false;
        resetTimer = 0f;
    }

    void Update()
    {
        

        if (isActivity || isFocusing) return;

        bool isSpecialFocus = isPeaPlantFocused || isRootNoduleFocused || isRhizobiumFocused;

        if (focusedObject == null && !isFocusing && !isResetting && !IsPointerOverUI())
        {
            RotateAroundModel();
        }
        else if (focusedObject != null && !isFocusing && !IsPointerOverUI() && !isSpecialFocus)
        {
            RotateAroundFocusedObject();
        }

        if (!isSpecialFocus) // Prevent zoom and look-at for special objects
        {
            HandleZoom();
            if (!isFocusing && !isResetting)
            {
                MaintainLookAtHeight();
            }
        }
    }

    void LateUpdate()
    {
        // Smoothly interpolate position and rotation
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, smoothSpeed * Time.deltaTime);

        if (isFocusing)
        {
            Vector3 desiredPosition;
            Quaternion desiredRotation;

            if (isPeaPlantFocused)
            {
                desiredPosition = peaPlantCameraPosition;
                desiredRotation = Quaternion.Euler(peaPlantCameraRotation);
            }
            else if (isRootNoduleFocused)
            {
                desiredPosition = rootNoduleCameraPosition;
                desiredRotation = Quaternion.Euler(rootNoduleCameraRotation);
            }
            else if (isRhizobiumFocused)
            {
                desiredPosition = rhizobiumCameraPosition;
                desiredRotation = Quaternion.Euler(rhizobiumCameraRotation);
            }
            else
            {
                desiredPosition = focusedObject.position + offset.normalized * focusDistance;
                desiredRotation = Quaternion.LookRotation(focusedObject.position - desiredPosition); // Use desiredPosition
            }

            targetPosition = desiredPosition;
            targetRotation = desiredRotation;

            if (Vector3.Distance(transform.position, desiredPosition) < 0.1f && 
                (!isPeaPlantFocused && !isRootNoduleFocused && !isRhizobiumFocused || 
                 Quaternion.Angle(transform.rotation, targetRotation) < 1f))
            {
                isFocusing = false;
                if (!isPeaPlantFocused && !isRootNoduleFocused && !isRhizobiumFocused)
                {
                    currentDistance = focusDistance;
                    offset = (transform.position - focusedObject.position).normalized * focusDistance;
                }
                else
                {
                    currentDistance = Vector3.Distance(transform.position, focusedObject.position);
                    offset = transform.position - focusedObject.position;
                    targetPosition = desiredPosition;
                    targetRotation = desiredRotation;
                }
            }
        }
        else if (isResetting)
        {

            targetPosition = resetPosition;
            targetRotation = resetRotation;

            resetTimer += Time.deltaTime;
            if (Vector3.Distance(transform.position, targetPosition) < 0.1f || resetTimer > 1f)
            {
                isResetting = false;
                offset = (resetPosition - model.position).normalized * currentDistance; // Use currentDistance
                currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
                resetTimer = 0f;
                isPeaPlantFocused = false;
                isRootNoduleFocused = false;
                isRhizobiumFocused = false;
            }
        }
        else if (isPeaPlantFocused)
        {
            targetPosition = peaPlantCameraPosition;
            targetRotation = Quaternion.Euler(peaPlantCameraRotation);
        }
        else if (isRootNoduleFocused)
        {
            targetPosition = rootNoduleCameraPosition;
            targetRotation = Quaternion.Euler(rootNoduleCameraRotation);
        }
        else if (isRhizobiumFocused)
        {
            targetPosition = rhizobiumCameraPosition;
            targetRotation = Quaternion.Euler(rhizobiumCameraRotation);
        }
    }

    void RotateAroundModel()
    {
        if (Input.GetMouseButton(0) && !isResetting)
        {
            float horizontal = Input.GetAxis("Mouse X") * rotationSpeed;
            float vertical = Input.GetAxis("Mouse Y") * rotationSpeed;

            Quaternion horizontalRotation = Quaternion.AngleAxis(horizontal, Vector3.up);
            offset = horizontalRotation * offset;

            Vector3 verticalAxis = Vector3.Cross(offset, Vector3.up).normalized;
            Quaternion verticalRotation = Quaternion.AngleAxis(-vertical, verticalAxis);
            Vector3 newOffset = verticalRotation * offset;

            Vector3 direction = newOffset.normalized;
            if (direction.y < 0)
            {
                direction.y = Mathf.Abs(direction.y);
                newOffset = direction * currentDistance;
            }

            offset = newOffset.normalized * currentDistance;
            targetPosition = model.position + offset;
            targetRotation = Quaternion.LookRotation(model.position - targetPosition);
        }
    }

    void RotateAroundFocusedObject()
    {
        if (Input.GetMouseButton(0)) // Already checked !isSpecialFocus in Update
        {
            float horizontal = Input.GetAxis("Mouse X") * rotationSpeed;
            float vertical = Input.GetAxis("Mouse Y") * rotationSpeed;

            Vector3 focusPoint = focusedObject.position;
            Quaternion horizontalRotation = Quaternion.AngleAxis(horizontal, Vector3.up);
            offset = horizontalRotation * offset;

            Vector3 verticalAxis = Vector3.Cross(offset, Vector3.up).normalized;
            Quaternion verticalRotation = Quaternion.AngleAxis(-vertical, verticalAxis);
            Vector3 newOffset = verticalRotation * offset;

            Vector3 direction = newOffset.normalized;
            if (direction.y < 0)
            {
                direction.y = Mathf.Abs(direction.y);
                newOffset = direction * focusDistance;
            }

            offset = newOffset.normalized * focusDistance;
            targetPosition = focusPoint + offset;
            targetRotation = Quaternion.LookRotation(focusPoint - targetPosition);
            currentDistance = focusDistance; // Reinforce focusDistance
        }
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0)
        {
            if (focusedObject != null) // Non-special focus case
            {
                float newDistance = currentDistance - scroll * zoomSpeed; // Positive scroll zooms in
                currentDistance = Mathf.Clamp(newDistance, focusDistance, maxDistance);

                // Use the current offset direction for smooth zooming
                Vector3 directionToTarget = offset.normalized; // Use existing offset direction
                targetPosition = focusedObject.position + directionToTarget * currentDistance;
                offset = directionToTarget * currentDistance; // Update offset consistently
                targetRotation = Quaternion.LookRotation(focusedObject.position - targetPosition);
            }
            else // Model case
            {
                currentDistance -= scroll * zoomSpeed;
                currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
                offset = offset.normalized * currentDistance;
                targetPosition = model.position + offset;
                targetRotation = Quaternion.LookRotation(model.position - targetPosition);
            }
        }
    }

    public void CustomZoomOut(float amount)
    {
        currentDistance += amount;
        currentDistance = Mathf.Clamp(currentDistance, focusedObject != null ? focusDistance : minDistance, maxDistance);
        if (focusedObject != null)
        {
            Vector3 directionToTarget = offset.normalized; // Use existing offset direction
            targetPosition = focusedObject.position + directionToTarget * currentDistance;
            offset = directionToTarget * currentDistance;
            targetRotation = Quaternion.LookRotation(focusedObject.position - targetPosition);
        }
        else
        {
            offset = offset.normalized * currentDistance;
            targetPosition = model.position + offset;
            targetRotation = Quaternion.LookRotation(model.position - targetPosition);
        }
    }

    private void MaintainLookAtHeight()
    {
        Transform target = focusedObject != null ? focusedObject : model;
        float height = focusedObject != null ? focusedLookAtHeight : lookAtHeight;
        Vector3 targetPoint = target.position + Vector3.up * height;
        // Only update rotation if significant change to avoid jitter
        Quaternion newRotation = Quaternion.LookRotation(targetPoint - targetPosition);
        if (Quaternion.Angle(targetRotation, newRotation) > 0.1f)
        {
            targetRotation = newRotation;
        }
    }

    public void FocusOnChild(Transform child)
    {
        if (focusedObject == child)
        {
            ResetFocus();
        }
        else
        {
            focusedObject = child;
            isFocusing = true;
            isResetting = false;

            ResetScale();
            child.transform.localScale = Vector3.one * FocusedScaleFactor;

            if (child.CompareTag(peaPlantTag))
            {
                isPeaPlantFocused = true;
                isRootNoduleFocused = false;
                isRhizobiumFocused = false;
                targetPosition = peaPlantCameraPosition;
                targetRotation = Quaternion.Euler(peaPlantCameraRotation);
                offset = targetPosition - child.position;
                currentDistance = Vector3.Distance(targetPosition, child.position);
            }
            else if (child.CompareTag(rootNoduleTag))
            {
                isPeaPlantFocused = false;
                isRootNoduleFocused = true;
                isRhizobiumFocused = false;
                targetPosition = rootNoduleCameraPosition;
                targetRotation = Quaternion.Euler(rootNoduleCameraRotation);
                offset = targetPosition - child.position;
                currentDistance = Vector3.Distance(targetPosition, child.position);
            }
            else if (child.CompareTag(rhizobiumTag))
            {
                isPeaPlantFocused = false;
                isRootNoduleFocused = false;
                isRhizobiumFocused = true;
                targetPosition = rhizobiumCameraPosition;
                targetRotation = Quaternion.Euler(rhizobiumCameraRotation);
                offset = targetPosition - child.position;
                currentDistance = Vector3.Distance(targetPosition, child.position);
            }
            else
            {
                isPeaPlantFocused = false;
                isRootNoduleFocused = false;
                isRhizobiumFocused = false;
                float angleRad = defaultFocusAngle * Mathf.Deg2Rad;
                Vector3 defaultDirection = new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad), -Mathf.Cos(angleRad)).normalized;
                offset = defaultDirection * focusDistance;
                targetPosition = focusedObject.position + offset;
                targetRotation = Quaternion.LookRotation(focusedObject.position - targetPosition);
                currentDistance = focusDistance;
            }
        }
    }

    void ResetScale()
    {
        Focus[] focusObjects = GameObject.FindObjectsByType<Focus>(FindObjectsSortMode.None);
        foreach (var focus in focusObjects)
        {
            focus.gameObject.transform.localScale = Vector3.one * UnfocusedScaleFactor;
        }
    }

    public void ResetFocus()
    {
        focusedObject = null;
        targetPosition = resetPosition;
        targetRotation = resetRotation;
        offset = (resetPosition - model.position).normalized * currentDistance; // Use currentDistance
        currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
        isFocusing = false;
        isResetting = true;
        resetTimer = 0f;
        isPeaPlantFocused = false;
        isRootNoduleFocused = false;
        isRhizobiumFocused = false;

        ResetScale();
    }

    bool IsPointerOverUI()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            // Get the GameObject under the pointer
            PointerEventData pointerData = new PointerEventData(EventSystem.current);
            pointerData.position = Input.mousePosition;
        
            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointerData, results);

            // Check if any of the hit objects are named "BG"
            foreach (RaycastResult result in results)
            {
                if (result.gameObject.name == "BG")
                {
                    return false; // Allow camera control when over "BG"
                }
            }
        
            return true; // Block camera control for other UI elements
        }
        return false; // Allow camera control when not over any UI
    }
}