using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Activity_Convection : MonoBehaviour
{
    [SerializeField] GameObject FirstArrow;
    [SerializeField] GameObject SecondArrow;

    public void StartActivity()
    {
        //Reset everything related to this activity.
        FindObjectOfType<MenuController>().isInPracticeMode = true;
        FirstArrow.SetActive(true);
    }
    #region Step 1
    [Header("Step_1")]
    public Animator SpoonAnimator;
    Vector3 SpoonInitialPosition;
    Vector3 SpoonInitialRotation;
    public void Step_1()//Move the spoon
    {
        SpoonInitialPosition = SpoonAnimator.transform.localPosition;
        SpoonInitialRotation = SpoonAnimator.transform.localRotation.eulerAngles;
        SpoonAnimator.enabled = true;
        SpoonAnimator.Play("SpoonAnimation", 0, 0f);
        StartCoroutine(SetFree(8, OnStep_1_Success));
    }
    public void OnStep_1_Success()
    {
        SecondArrow.SetActive(true);
    }
    #endregion

    #region Step 2
    [Header("Step_2")]
    public GameObject BlueFireFlame;
    public Transform FireFocusPoint;
    public Transform FinalFocusPoint;
    public GameObject ShowProcessButton;
    public Water water;
    public GameObject VFX_DissolveEffect;
    public void Step_2()
    {
        BlueFireFlame.SetActive(true);
        FindObjectOfType<CameraController>().FocusOnChild(FireFocusPoint);
        StartCoroutine(SetFree(2, OnStep_2_Success));
    }
    void OnStep_2_Success()
    {
        ShowProcessButton.GetComponent<Button>().onClick.RemoveAllListeners();
        ShowProcessButton.GetComponentInChildren<TMP_Text>().text = $"Show Process";
        ShowProcessButton.SetActive(true);
        ShowProcessButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            //FindObjectOfType<CameraController>().CustomZoomOut(2);
            FindObjectOfType<CameraController>().FocusOnChild(FinalFocusPoint);
            MixTheWater();//I have set 8 seconds to finish this transition so take 8 as the time to run next big thing
            Invoke(nameof(OnMiXWaterSuccess), 9);
            ShowProcessButton.SetActive(false);
        });
    }
    void MixTheWater()
    {
        water.MixTheWaterNow = true;
        VFX_DissolveEffect.SetActive(true);
        Invoke(nameof(HideTheParticles), 3);
    }
    void HideTheParticles()
    {
        SpoonAnimator.enabled = false;
        SpoonAnimator.transform.localPosition = SpoonInitialPosition;
        SpoonAnimator.transform.localRotation = Quaternion.Euler(SpoonInitialRotation);
    }

    void OnMiXWaterSuccess()
    {
        VFX_DissolveEffect.SetActive(false);
        ShowProcessButton.GetComponent<Button>().onClick.RemoveAllListeners();
        ShowProcessButton.GetComponentInChildren<TMP_Text>().text = $"Reset Activity";
        ShowProcessButton.SetActive(true);
        ShowProcessButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            ResetConvectionActivity();
            ShowProcessButton.SetActive(false);
        });
    }
    #endregion

    #region Utility
    IEnumerator SetFree(float t, Action callback)
    {
        yield return new WaitForSeconds(t);
        callback.Invoke();
    }
    public void ResetConvectionActivity()
    {
        VFX_DissolveEffect.SetActive(false);
        BlueFireFlame.SetActive(false);
        SpoonAnimator.enabled = false;
        SpoonAnimator.transform.localPosition = SpoonInitialPosition;
        SpoonAnimator.transform.localRotation = Quaternion.Euler(SpoonInitialRotation);
        water.ResetWater();
        //FindObjectOfType<CameraController>().CustomZoomOut(8);
        CameraController.instance.model = GameManager.instance.Convection_Activity_GO.transform;
        MenuController.instance.isInPracticeMode = false;
    }
    #endregion
}
