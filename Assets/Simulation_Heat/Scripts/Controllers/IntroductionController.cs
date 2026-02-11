using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class IntroductionController : MonoBehaviour
{
    [SerializeField] TMP_Text IntroductionText;

    public static IntroductionController instance;
    private void Awake()
    {
        instance = this;
    }

    private void OnEnable()
    {
        SetIntroText();
    }
    public void UpdateTheText()
    {
        SetIntroText();
    }
    void SetIntroText()
    {
        StateManager.GameState gameState = StateManager.instance.ActiveState;
        if(gameState == StateManager.GameState.Main)
        {
            IntroductionText.text = GameManager.instance.heatMain.simulationIntroduction;
        }
        else if(gameState == StateManager.GameState.Conduction)
        {
            IntroductionText.text = GameManager.instance.heatConduction.simulationIntroduction;
        }
        else if (gameState == StateManager.GameState.Convection)
        {
            IntroductionText.text = GameManager.instance.heatConvection.simulationIntroduction;
        }
        else if (gameState == StateManager.GameState.Radiation)
        {
            IntroductionText.text = GameManager.instance.heatRadiation.simulationIntroduction;
        }
    }
}
