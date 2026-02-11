using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TabManager : MonoBehaviour
{
    public Sprite activeSprite;
    public Sprite inactiveSprite;
    public Vector2 activeSizeDelta;
    public Vector2 inactiveSizeDelta;

    [Header("Buttons")]
    public List<Button> buttons;
    private void Start()
    {
        ResetAllButtons();
    }
    public void ResetAllButtons()
    {
        foreach(var button in buttons)
        {
            button.GetComponent<Image>().sprite = inactiveSprite;
            button.GetComponent<RectTransform>().sizeDelta = inactiveSizeDelta;
        }
    }
    public void OnClickContinueButtonInIntro()
    {
        OnClickButtons(0);
    }
    public void OnClickButtons(int index)
    {
        ResetAllButtons();
        buttons[index].GetComponent<Image>().sprite = activeSprite;
        buttons[index].GetComponent<RectTransform>().sizeDelta = activeSizeDelta;
        GameManager.instance.TurnOffAll();
        MenuController.instance.TurnOffAllLabels();
        if(index == 0)
        {
            StateManager.instance.ChangeState(StateManager.GameState.Conduction);
            //All the other things that needs to be updated goes here like camera will go around here from now.
            CameraController.instance.model = GameManager.instance.Conduction_Activity_GO.transform;
            GameManager.instance.Conduction_Activity_GO.SetActive(true);
            if(MenuController.instance.IsLabelsOn)
            {
                MenuController.instance._conductionLabels.SetActive(true);
            }
        }
        else if (index == 1)
        {
            StateManager.instance.ChangeState(StateManager.GameState.Convection);
            CameraController.instance.model = GameManager.instance.Convection_Activity_GO.transform;
            GameManager.instance.Convection_Activity_GO.SetActive(true);
            if (MenuController.instance.IsLabelsOn)
            {
                MenuController.instance._convectionLabels.SetActive(true);
            }
        }
        else if (index == 2)
        {
            StateManager.instance.ChangeState(StateManager.GameState.Radiation);
            CameraController.instance.model = GameManager.instance.Radiation_Activity_GO.transform;
            GameManager.instance.Radiation_Activity_GO.SetActive(true);
            if (MenuController.instance.IsLabelsOn)
            {
                MenuController.instance._radiationLabels.SetActive(true);
            }
        }
        if(IntroductionController.instance)
        {

            IntroductionController.instance.UpdateTheText();
        }
    }
}
