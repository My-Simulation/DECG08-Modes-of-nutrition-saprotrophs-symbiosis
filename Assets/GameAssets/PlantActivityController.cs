using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class PlantActivityController : MonoBehaviour
{
    public Plant[] plants;
    public GameObject headerPanel;
    public TMP_Text headerText;
    public GameObject arrow;
    [FormerlySerializedAs("descriptionPanel")] public GameObject messagePanel;
    [FormerlySerializedAs("descriptionText")] public TMP_Text messageText;
    [FormerlySerializedAs("descriptionOKButton")] public Button messageOkButton;
    public GameObject questionPanel;
  //  public GameObject Feedback;
    public TMP_Text questionText;
    public TMP_Text FeedbackTxt;
    public Button[] optionButtons; // Array of 4 buttons
    public Button submitButton;
    public Button continueButton;
    public GameObject rightPanel;

    public Sprite defaultSprite;    // Default button sprite
    public Sprite selectedSprite;   // Sprite when answer is selected
    public Sprite correctSprite;    // Sprite for correct answer
    public Sprite incorrectSprite;  // Sprite for incorrect answer

    private int currentPlantIndex = 0;
    private Plant currentPlant;
    private int selectedOption = -1;

    public BubbleParticleController BubbleParticleController;
    public GameObject Sun;
    public GameObject Rays;

    [Header("Assign Waypoints in the Scene")]
    public Transform[] waypoints;

    [Header("Object to move")]
    public GameObject objectToMove;
    private Vector3 objectToMoveOriginalPos;

    [Header("Movement settings")]
    public float moveTime = 1f;             // Time to move between each waypoint
    public LeanTweenType easeType = LeanTweenType.easeInOutQuad;

    public Transform rootTransform;
    public GameObject rhizobium;
    public GameObject peaplant;

    public GameObject[] arrows;

    public float originalLabel;
    public float newLabel;

    public CameraController CameraController;

    public Color feedbackRedColor;
    public Color feedbackGreenColor;
    public Color labelRedColor;
    public Color labelGreenColor;

    private void OnEnable()
    {
        objectToMoveOriginalPos = objectToMove.transform.position;
        // Hide all panels initially

        //  CameraController.isActivity = true;
        Ykt_CameraMovement.Instance.ResetToDefaultForActivity(StopCameraInActivity);
      
       // CameraController.isResetting = true;

        headerPanel.SetActive(false);
        rightPanel.SetActive(false);
        CloseAllarrows();
        messagePanel.SetActive(false);
        questionPanel.SetActive(false);
        Sun.gameObject.SetActive(false);
        Rays.gameObject.SetActive(false);
        BubbleParticleController.DestroyAllBubbles();

      //  Invoke("StopCameraInActivity", 2f);

        // Start the activity with the first plant
        if (plants.Length > 0)
        {
            currentPlantIndex = 0;
            currentPlant = plants[currentPlantIndex];
            ShowHeader();
        }
    }

    public void StopCameraInActivity()
    {
        Ykt_CameraMovement.Instance.isActivity = true;
        Debug.Log("Call me");
    }

    private void ShowHeader()
    {
        if (currentPlant.data.headerPopup != "")
        {
            headerText.text = currentPlant.data.headerPopup;
            headerPanel.SetActive(true);
            if(currentPlantIndex == 3)
            {
               // currentPlantIndex++;
            }
        }
        ShowArrow();
            RemovePeaPlantListener();
            currentPlant.GetComponent<BoxCollider>().enabled = true;
            // Wait 2 seconds before showing the arrow

    }

    public void CloseAllarrows()
    {
        foreach (var arrow in arrows)
        {
            arrow.SetActive(false);
        }
    }


    private void ShowArrow()
    {
        //headerPanel.SetActive(false);
        CloseAllarrows();
        //arrows[4].transform.position = new Vector3(7.3f, 6.7f, -0.25f);
        arrows[currentPlantIndex].SetActive(true);

    }

    public async void OnPlantClicked(Plant plant)
    {
        if (!MenuController.instance.isInteractable)
        {
            plant.GetComponent<BoxCollider>().enabled = false;
            Sun.gameObject.SetActive(false);
            Rays.gameObject.SetActive(false);

           // AudioManager.Instance.StopCurrentAudio();
            AudioManager3.instance.StopAudioToBePlayedFromLanguageChange();
            BubbleParticleController.DestroyAllBubbles();

            if (plant == currentPlant && plant.data.plantName != "Root" && plant.data.plantName != "Rhizobium Bacteria")
            {
                arrows[3].SetActive(false);
                headerPanel.SetActive(false);
                //CloseAllarrows();
                await MovePlantCloserToCamera();
                //ShowDescription();
            }
            else if (plant.data.plantName == "Root")
            {
                CloseAllarrows();
                arrows[4].gameObject.SetActive(false);
                headerPanel.SetActive(false);
                //   arrows[4].gameObject.SetActive(true);
                Vector3 cameraPos = Camera.main.transform.position;
                Vector3 targetPos = cameraPos - plants[plants.Length - 2].targetOffset;
                LeanTween.move(rhizobium.gameObject, targetPos, 2f).setEase(LeanTweenType.easeInOutQuad).setOnComplete(() =>
                {
                    objectToMove.transform.position = objectToMoveOriginalPos;
                    objectToMove.SetActive(true);
                    headerText.text = plants[plants.Length - 1].data.headerPopup;
                // headerText.text = plants[plants.Length - 1].data.headerPopup;
                CloseAllarrows();
                    headerPanel.SetActive(false);
                    arrows[5].gameObject.SetActive(true);
                    rhizobium.gameObject.GetComponent<BoxCollider>().enabled = true;
                });
                //LeanTween.scale(rhizobium.gameObject, Vector3.one, 1.5f).setEase(LeanTweenType.easeInOutQuad);
            }
            else
            {
                if (plant.data.plantName == "Rhizobium Bacteria")
                {
                    headerPanel.SetActive(false);
                    CloseAllarrows();
                    currentPlant.gameObject.GetComponent<BoxCollider>().enabled = false;
                    LeanTween.move(plant.gameObject, rootTransform, 1.5f).setEase(LeanTweenType.easeInOutQuad).setOnComplete(
                        () =>
                        {
                            MoveThroughWaypoints();
                        });
                }
            }
        }
    }

    private async Task MovePlantCloserToCamera()
    {
        Vector3 cameraPos = Camera.main.transform.position;
        CloseAllarrows();
        // Calculate the target position using the plant's targetOffset
        Vector3 targetPos = cameraPos - currentPlant.targetOffset;

        LeanTween.move(currentPlant.gameObject, targetPos, 2f)
            .setEase(LeanTweenType.easeInOutQuad)
            .setOnComplete(() =>
            {
                // Optional: Trigger animation if applicable
                if (currentPlant.data != null && currentPlant.data.isAnimation)
                {
                    ShowAnimationActivity(currentPlantIndex);
                }

                if (currentPlant.data.plantName == "Pea Plant")
                {
                    arrows[4].gameObject.SetActive(true);
                    Debug.LogError("current " + currentPlant.data.plantName );
                    CloseAllarrows();
                    arrows[4].SetActive(true);
                    currentPlant.gameObject.GetComponent<BoxCollider>().enabled = false;
           
                    currentPlantIndex++;
                    Debug.LogError("current " + currentPlant.data.plantName);
                    ShowHeader();
                    //headerText.text = plants[plants.Length - 1].data.headerPopup;
                    if (currentPlantIndex < plants.Length)
                    {
                        currentPlant = plants[currentPlantIndex];
                        currentPlant.gameObject.GetComponent<BoxCollider>().enabled = true;
                
                        return;
                    }
                    else
                    {
                        Debug.Log("Activity Completed");

                       
                    }
                }

                if (currentPlant.data.plantName != "Rhizobium Bacteria" || currentPlant.data.plantName != "Root")
                {
                    ShowDescription();
                }
            });

        if (currentPlant.data.plantName != "Symbiotic plant")
        {
           

            
        }

    }


    public void RemovePeaPlantListener()
    {
        peaplant.GetComponent<BoxCollider>().enabled = false;
        rhizobium.GetComponent<BoxCollider>().enabled = false;
        rootTransform.GetComponent<BoxCollider>().enabled = false;
    }

    public void ShowPeaPlantActivity()
    {
        //Show Arrow
        //show header
        objectToMove.SetActive(true);
        //wait one sec

        

        //move o2 and plant towards root
        LeanTween.move(rhizobium.gameObject, rootTransform, 2f).setEase(LeanTweenType.easeInOutQuad).setOnComplete(() =>
        {
            MoveThroughWaypoints();
        });
        // move 02 with particle effect

    }



    public void ShowAnimationActivity(int index)
    {
        switch (index)
        {
              case 0:
                  ShowAlgaeActivity();
                  break;
        }
    }


    public void ShowAlgaeActivity()
    {
           //show bubble 
           BubbleParticleController.gameObject.SetActive(true);
           BubbleParticleController.StartBubbleAnimations();
           //show sun
           Sun.gameObject.SetActive(true);
           Rays.gameObject.SetActive(true);
           //show o2 co2 panel
           rightPanel.SetActive(true);
    }

    private void ShowDescription()
    {
        messageText.text = currentPlant.data.messageText;
        ResizeMessage();
        messagePanel.SetActive(true);
        messageOkButton.onClick.RemoveAllListeners();
        messageOkButton.onClick.AddListener(OnDescriptionOKClicked);
    }

    public void ResizeMessage()
    {
        RectTransform rt = messageText.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(rt.sizeDelta.x,currentPlant.data.messageTextSize);
        Debug.Log($"Resizing messagePanel to height: {currentPlant.data.messageTextSize}, Actual size: {rt.sizeDelta.y}");

    }

    public void MoveThroughWaypoints()
    {
        // Make sure we have at least 2 waypoints
        if (waypoints == null || waypoints.Length < 2 || objectToMove == null)
        {
            Debug.LogWarning("Not enough waypoints or no object assigned!");
            return;
        }

        headerText.text = "The nitrogen compound is now used by plants to support their growth.";
        headerPanel.SetActive(true);

        // Optionally snap the object to the first waypoint before starting
        objectToMove.transform.position = waypoints[0].position;

        // Create a LeanTween sequence
        LTSeq sequence = LeanTween.sequence();

        // Append each move to the sequence
        for (int i = 1; i < waypoints.Length; i++)
        {
            Vector3 nextPos = waypoints[i].position;

            // Append a move tween
            sequence.append(
                LeanTween.move(objectToMove, nextPos, moveTime)
                    .setEase(easeType)
            );
        }

        // Optionally, do something when the final waypoint is reached
        sequence.append(() =>
        {
            headerPanel.SetActive(false);
            messageText.text = plants[5].data.messageText;
            RectTransform rt = messagePanel.GetComponent<RectTransform>();
            // rt.sizeDelta = new Vector2(rt.sizeDelta.x,);
            currentPlant = plants[5];
            Debug.LogError(currentPlant.data.messageTextSize + "before");
            ResizeMessage();
           // rt.sizeDelta = new Vector2(rt.sizeDelta.x, currentPlant.data.messageTextSize);
            messagePanel.SetActive(true);
            messageOkButton.onClick.RemoveAllListeners();
            messageOkButton.onClick.AddListener((() =>
            {
                messagePanel.SetActive(false);
                LeanTween.move(plants[3].gameObject, plants[3].originalPosition, 1.5f).setEase(LeanTweenType.easeInOutQuad).setOnComplete(
                    () =>
                    {
                        objectToMove.transform.position = objectToMoveOriginalPos;
                        objectToMove.SetActive(false);
                        Debug.LogError(currentPlantIndex + "before");
                       // currentPlantIndex = 5;
                       // cu
                        Debug.LogError(currentPlantIndex + "after");
                        ShowQuestion();
                    });
            }));
        });
    }

    private void OnDescriptionOKClicked()
    {
        messagePanel.SetActive(false);
        rightPanel.SetActive(false);
        MovePlantBack();

        BubbleParticleController.gameObject.SetActive(false);
        //show sun
        Sun.gameObject.SetActive(false);
        Rays.gameObject.SetActive(false);
        BubbleParticleController.DestroyAllBubbles();
    }

    private void MovePlantBack()
    {
        LeanTween.move(currentPlant.gameObject, currentPlant.originalPosition, 1.5f).setEase(LeanTweenType.easeInOutQuad).setOnComplete(
            () =>
            {
                ShowQuestion();
            });
    }


    private void ShowQuestionRizo()
    {
        questionText.text = plants[5].data.question;
        selectedOption = -1;
        ResetAllSprites();
        ResizeQuestion();
        for (int i = 0; i < optionButtons.Length; i++)
        {
            optionButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = plants[5].data.options[i];
            int index = i;
            optionButtons[i].onClick.RemoveAllListeners();
            optionButtons[i].onClick.AddListener(() => SelectOption(index));
        }
        submitButton.gameObject.SetActive(false);
        continueButton.gameObject.SetActive(false);
        submitButton.onClick.RemoveAllListeners();
        submitButton.onClick.AddListener(OnSubmitClicked);
        continueButton.onClick.RemoveAllListeners();
        continueButton.onClick.AddListener(OnFeedbackOKClicked);
        questionPanel.SetActive(true);
    }

    private void ShowQuestion()
    {
        questionText.text = currentPlant.data.question;
        selectedOption = -1;
        ResetAllSprites();
        ResizeQuestion();
            Debug.LogError(currentPlant.data.options.Length + currentPlant.data.plantName);
        for (int i = 0; i < optionButtons.Length; i++)
        {
            optionButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = currentPlant.data.options[i];
            int index = i;
            optionButtons[i].onClick.RemoveAllListeners();
            optionButtons[i].onClick.AddListener(() => SelectOption(index));
        }
        submitButton.gameObject.SetActive(false);
        continueButton.gameObject.SetActive(false);
        submitButton.onClick.RemoveAllListeners();
        submitButton.onClick.AddListener(OnSubmitClicked);
        continueButton.onClick.RemoveAllListeners();
        continueButton.onClick.AddListener(OnFeedbackOKClicked);
        questionPanel.SetActive(true);
        FeedbackTxt.gameObject.SetActive(false);
        FeedbackTxt.text = "";
        SetButtonsState(true);
    }

    public void ResizeQuestion()
    {
        RectTransform rt = questionText.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(rt.sizeDelta.x, currentPlant.data.quesTextSize);

        foreach (var btn in optionButtons)
        {
            RectTransform rt1 = btn.GetComponent<RectTransform>();
            if (currentPlantIndex == 1 )
            {
                rt1.sizeDelta = new Vector2(rt1.sizeDelta.x, newLabel);
            }
            else if(currentPlantIndex == 4 )
            {

                rt1.sizeDelta = new Vector2(rt1.sizeDelta.x, newLabel);
                Debug.LogError("currentPlantIndex =" +  currentPlantIndex + "length is " + rt1.sizeDelta.y );
            } else if(currentPlantIndex == 6 )
            {

                rt1.sizeDelta = new Vector2(rt1.sizeDelta.x, newLabel);
                Debug.LogError("currentPlantIndex =" +  currentPlantIndex + "length is " + rt1.sizeDelta.y );
            }
            else
            {
                rt1.sizeDelta = new Vector2(rt1.sizeDelta.x, originalLabel);
            }
        }
    }
    public Color selectedColor;
    private void SelectOption(int index)
    {

        if (selectedOption != -1 && selectedOption != index)
        {
            optionButtons[selectedOption].GetComponent<Image>().sprite = defaultSprite;
        }

        foreach (var btn in optionButtons)
        {
            btn.GetComponent<Image>().color = Color.white;
        }

        // Select the new answer
        selectedOption = index;
        optionButtons[index].GetComponent<Image>().color = selectedColor;
        //optionButtons[index].GetComponent<Image>().sprite = selectedSprite;
        submitButton.gameObject.SetActive(true); // Enable submit button
        selectedOption = index; 
        // Optionally, add visual feedback like highlighting the selected button
    }

    private void OnSubmitClicked()
    {
        if (selectedOption == -1) return;
        ResetButtonStates(); // Reset all buttons before applying new state
        FeedbackTxt.gameObject.SetActive(true);
        if (selectedOption == currentPlant.data.correctOptionIndex)
        {
           // AudioManager.Instance.PlaySound(AudioManager.SoundType.Correct);
            AudioManager3.instance.Play(5);
            optionButtons[selectedOption].GetComponent<Image>().color =labelGreenColor; // Reset color
            optionButtons[selectedOption].transform.GetChild(1).gameObject.SetActive(true); // Reset
                                                                                            // color
            FeedbackTxt.text = "Correct!";
            FeedbackTxt.color = feedbackGreenColor;

        }
        else
        {
            optionButtons[selectedOption].GetComponent<Image>().color = labelRedColor; // Reset color
          //  AudioManager.Instance.PlaySound(AudioManager.SoundType.Incorrect);
            AudioManager3.instance.Play(6);
            optionButtons[selectedOption].transform.GetChild(2).gameObject.SetActive(true);
            optionButtons[currentPlant.data.correctOptionIndex].GetComponent<Image>().color = labelGreenColor; // Reset color
            FeedbackTxt.text = "Incorrect!";
            FeedbackTxt.color = feedbackRedColor;
            optionButtons[currentPlant.data.correctOptionIndex].transform.GetChild(1).gameObject.SetActive(true);

        }
        submitButton.gameObject.SetActive(false);
        continueButton.gameObject.SetActive(true);
        SetButtonsState(false);
       
        
    }

    void SetButtonsState(bool isOn)
    {
        foreach (var b in optionButtons)
        {
            b.interactable = isOn;
        }
    }

    void ResetButtonStates()
    {
        foreach (var b in optionButtons)
        {
            b.GetComponent<Image>().color = Color.white;
            // Only reset to default sprite if it hasn't been submitted as correct/incorrect
            if (b.GetComponent<Image>().sprite != correctSprite &&
                b.GetComponent<Image>().sprite != incorrectSprite)
            {
                b.GetComponent<Image>().sprite = defaultSprite;
            }
        }
    }

    void ResetAllSprites()
    {
        foreach (var b in optionButtons)
        {
            b.GetComponent<Image>().color = Color.white;
            b.GetComponent<Image>().sprite = defaultSprite;
            b.transform.GetChild(1).gameObject.SetActive(false);
            b.transform.GetChild(2).gameObject.SetActive(false);
        }
    }

    private void OnFeedbackOKClicked()
    {
        questionPanel.SetActive(false);
        ResetAllSprites();
        // Proceed to the next plant or end the activity
        Debug.LogError("index " + currentPlantIndex);
        currentPlantIndex++;
        Debug.LogError("index after " + currentPlantIndex);
        if (currentPlantIndex < 7)
        {
            if (currentPlantIndex == 5)
            {
                currentPlantIndex++;
                currentPlant = plants[currentPlantIndex];
                ShowHeader();
            }
            else
            {
                currentPlant = plants[currentPlantIndex];
                ShowHeader();
            }
        }
        else
        {
            Debug.Log("Activity Completed");
            headerText.text = "Activity is Complete";
            headerPanel.SetActive(true);
        }
        SetButtonsState(true);
        ResizeQuestion();
    }

    public void OnDisable()
    {
        CloseAllarrows();
       // CameraController.isActivity = false;
        Ykt_CameraMovement.Instance.isActivity = false;
        questionPanel.SetActive(false);
        rightPanel.SetActive(false);
        headerPanel.SetActive(false);
        messagePanel.SetActive(false);
        Sun.gameObject.SetActive(false);
        Rays.gameObject.SetActive(false);
        BubbleParticleController.DestroyAllBubbles();
        ResetPlantPos();
        CloseAllarrows();
        ResetAllSprites();
       // CameraController.enabled = true;
        Ykt_CameraMovement.Instance.enabled = true;
    }

    public void ResetPlantPos()
    {
        foreach (var plant in plants)
        {
            plant.transform.position = plant.originalPosition;
        }
    }

}