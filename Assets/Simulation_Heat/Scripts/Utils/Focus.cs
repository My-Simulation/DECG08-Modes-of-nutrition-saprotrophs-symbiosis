using UnityEngine;
using UnityEngine.UI;

public class Focus : MonoBehaviour
{
    public Transform targetTransform;
    private CameraController cameraController;
    public Transform targetModel;
    public Transform Gap;
    [HideInInspector] public Transform transformLabel;
    private LineRenderer lineRenderer;
    bool isFocused;
    public GameObject knobPrefab; // Assign a UI Image prefab in inspector
    private GameObject knobInstance; // Instance of the knob
    private bool hasRenderedLine = false; // Track if we've rendered once
    private Image knobImage;

    public float width = 0.015f;
    public float lineAttachFactor = 0.08f;
    [Header("Label config and Target")]
    public YatOrbitAngleConfig labelConfig;
    public bool isLine = false;

    private void Start()
    {
        cameraController = FindAnyObjectByType<CameraController>();
        transformLabel = transform.GetChild(0).transform;
        // Get or add LineRenderer component
        lineRenderer = gameObject.GetComponent<LineRenderer>();
        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
        }

        // Basic LineRenderer setup
        if (isLine)
        {
            lineRenderer.startWidth = 0.003f;
            lineRenderer.endWidth = 0.014f;
        }
        else
        {
            lineRenderer.startWidth = 0.01f;
            lineRenderer.endWidth = 0.025f;
        }

       
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.endColor = new Color(0.5f, 0.5f, 0.5f, 1);
        lineRenderer.startColor = new Color(0.5f, 0.5f, 0.5f, 1f);
        lineRenderer.positionCount = 2;

        // Initially enable LineRenderer (will be adjusted in Update based on label type)
        lineRenderer.enabled = true;
    }

    //public void OnClickFocusButton()
    //{
    //    bool isSpecialPlant = transform.name == "Autotrophic Plant" || 
    //                          transform.name == "Insectivorous Plant" || 
    //                          transform.name == "Parasitic Plant" || 
    //                          transform.name == "Saprophytic plant";

    //    if (!isSpecialPlant)
    //    {
    //        EnableDisablePeaPlantLabel(true);
    //        Invoke("EnableCanvas", 1f);
    //    }
    //    else
    //    {
    //        EnableDisablePeaPlantLabel(false);
    //        Invoke("DisableCanvas", 1f);
    //    }

    //    TipsManager.instance.ResetAllLabels();
    //    if (cameraController.focusedObject != targetModel)
    //    {
    //        TipsManager.instance.SetThisActive(transformLabel.GetComponent<Image>());
    //    }
    //    else
    //    {
    //        EnableDisablePeaPlantLabel(false);
    //        Invoke("DisableCanvas", 1f);
    //    }

    //    cameraController.FocusOnChild(targetModel);
    //}
    public bool isFocus;
    private static GameObject currentlyFocusedButton = null; // Track the focused button

    public void OnClickFocusButton()
    {
        bool isSpecialPlant = transform.name == "Autotrophic Plant" ||
                              transform.name == "Insectivorous Plant" ||
                              transform.name == "Parasitic Plant" ||
                              transform.name == "Saprophytic plant";

        // If this button is already focused, unfocus it
        if (isFocus)
        {
            isFocus = false;
            TipsManager.instance.ResetAllLabels();
            // cameraController.ResetToDefault();
            Ykt_CameraMovement.Instance.ResetToDefault();
            currentlyFocusedButton = null;
            EnableDisablePeaPlantLabel(false);
            Invoke("DisableCanvas", 1f);
           // AudioManager.Instance.StopCurrentAudio();
        }
        else
        {
            // Unfocus the previously focused button, if any
            if (currentlyFocusedButton != null && currentlyFocusedButton != gameObject)
            {
                var previousButton = currentlyFocusedButton.GetComponent<Focus>();
                if (previousButton != null)
                {
                    previousButton.isFocus = false;
                }
            }

            // Focus this button
            isFocus = true;
            currentlyFocusedButton = gameObject;
            TipsManager.instance.ResetAllLabels();

            if (!isSpecialPlant)
            {
                EnableDisablePeaPlantLabel(true);
                Invoke("EnableCanvas", 1f);
            }
            else
            {
                EnableDisablePeaPlantLabel(false);
                Invoke("DisableCanvas", 1f);
            }

            TipsManager.instance.SetThisActive(transformLabel.GetComponent<Image>());
            //cameraController.FocusOnChild(targetModel);
            Ykt_CameraMovement.Instance.SetNewAngleAndTarget(labelConfig, targetModel);
        }
    }

    public void ShowPeaPlant()
    {
        var currentPlant = MenuController.instance.PeaPlant.transform.GetComponent<Plant>();
        Vector3 cameraPos = Camera.main.transform.position;
        Vector3 targetPos = cameraPos - currentPlant.targetOffset;

        LeanTween.move(currentPlant.gameObject, targetPos, 2f)
            .setEase(LeanTweenType.easeInOutQuad)
            .setOnComplete(() =>
            {
                EnableDisablePeaPlantLabel(true);
            });
    }

    public void RestPeaPlant()
    {
        EnableDisablePeaPlantLabel(false);
        var currentPlant = MenuController.instance.PeaPlant.transform.GetComponent<Plant>();
        LeanTween.move(currentPlant.gameObject, currentPlant.originalPosition, 1.5f)
            .setEase(LeanTweenType.easeInOutQuad);
    }

    public void EnableDisablePeaPlantLabel(bool isEnable)
    {
        foreach (var plant in MenuController.instance.peaplantLabel)
        {
            plant.SetActive(isEnable);
        }
    }

    public void EnableCanvas()
    {
        foreach (var plant in MenuController.instance.peaplantLabel)
        {
            plant.transform.GetChild(0).gameObject.SetActive(true);
        }
    }

    public void DisableCanvas()
    {
        foreach (var plant in MenuController.instance.peaplantLabel)
        {
            plant.transform.GetChild(0).gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (targetModel != null && lineRenderer != null && transformLabel != null)
        {
            // Check if this label is part of peaplantLabel
            bool isPeaPlantLabel = false;
            foreach (var plant in MenuController.instance.peaplantLabel)
            {
                if (plant == transformLabel.parent.gameObject)
                {
                    isPeaPlantLabel = true;
                    break;
                }
            }

            // Determine if LineRenderer should be enabled
            bool shouldEnableLineRenderer;
            if (isPeaPlantLabel)
            {
                // For peaplantLabel, enable LineRenderer only if its canvas is active
                shouldEnableLineRenderer = transformLabel.parent.GetChild(0).gameObject.activeSelf;
            }
            else
            {
                // For other plants/labels, always enable LineRenderer
                shouldEnableLineRenderer = true;
            }

            lineRenderer.enabled = shouldEnableLineRenderer;

            if (shouldEnableLineRenderer)
            {
                // Calculate middle point with a bend
                Vector3 startPos = Gap.position;
             //   Vector3 startPos = transformLabel.position - Vector3.up * lineAttachFactor;
                Vector3 endPos = targetModel.position;
                Vector3 midPoint = (startPos + endPos) / 3f;
                Vector3 bendOffset = Vector3.left * 1f;
                midPoint += bendOffset;

                // Update line positions
                lineRenderer.SetPosition(0, startPos);
                lineRenderer.SetPosition(1, endPos);

                // Instantiate knob on first render and position it
                if (!hasRenderedLine && knobPrefab != null && knobInstance == null)
                {
                    knobInstance = Instantiate(knobPrefab, transform);
                    knobImage = knobInstance.GetComponentInChildren<Image>();
                    hasRenderedLine = true;
                }

                // Update knob position if it exists
                if (knobInstance != null)
                {
                    knobInstance.transform.position = endPos;
                    knobInstance.SetActive(true);
                }
            }
            else if (knobInstance != null)
            {
                knobInstance.SetActive(false); // Hide knob when line isn't rendered
            }
        }
        else if (knobInstance != null)
        {
            knobInstance.SetActive(false); // Hide knob when line isn't rendered
        }
    }

    private void OnDestroy()
    {
        if (knobInstance != null)
        {
            Destroy(knobInstance); // Clean up when object is destroyed
        }
    }

    public void SetToCyan()
    {
        if (lineRenderer == null) return;

        lineRenderer.endColor = new Color(0, 1, 1, 1);
        lineRenderer.startColor = new Color(0, 1, 1, 0.01f);
        if (knobImage != null)
        {
            knobImage.color = new Color(0, 1, 1, 1);
        }
    }

    public void ResetToGrey()
    {
        if (lineRenderer == null) return;
        lineRenderer.endColor = new Color(0.5f, 0.5f, 0.5f, 1);
        lineRenderer.startColor = new Color(0.5f, 0.5f, 0.5f, 1f);
        if (knobImage != null)
        {
            knobImage.color = new Color(0.5f, 0.5f, 0.5f, 1);
        }
    }
}