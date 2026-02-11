using UnityEngine;

[CreateAssetMenu(fileName = "PlantData", menuName = "Plant/Data", order = 1)]
public class PlantData : ScriptableObject
{
    public string plantName;
    [TextArea]
    public string labelIntroduction;
    public string quesIntroduction;
    public string headerPopup;
    public string question;
    public string[] options; // Array of 4 options
    public int correctOptionIndex;
    public bool isAnimation;

    [Header("LabelActivitySize")] 
    public float labelTextSize;
    public float quesTextSize;

    [Header("Message")] 
    [TextArea]
    public string messageText;
    public float messageTextSize;


}