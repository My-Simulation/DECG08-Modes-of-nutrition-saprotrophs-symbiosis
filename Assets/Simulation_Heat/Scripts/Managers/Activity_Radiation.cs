using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Activity_Radiation : MonoBehaviour
{
    #region Unity Essentials
    #endregion

    #region Activity Startup
    [SerializeField] Sun sun;
    [SerializeField] float timeToHeat;
    [SerializeField] GameObject CommonButton;
    [SerializeField] GameObject HeaderPopup;
    [SerializeField] TMP_Text HeaderText;
    public void StartActivity()
    {
        _sun.SetActive(true);
        sun.StartSun();
        StartCoroutine(Step_1(timeToHeat));
        StartCoroutine(RotateClock(timeToHeat));
    }
    IEnumerator RotateClock(float _time)
    {
        float t = 0;
        while(t<_time)
        {
            t += Time.deltaTime;
            yield return null;
            Quaternion newRotation = Quaternion.Euler(0f, 0f, t * 6);
            if (ClockNeedle)
            {
                ClockNeedle.transform.localRotation = newRotation;
            }
        }

    }
    #endregion
    #region Step 1 (Heat the water and turn on the steam effects)
    [SerializeField] GameObject SteamVFX_1;
    [SerializeField] GameObject SteamVFX_2;
    [SerializeField] float timeToLetUserMeasureTemparature;
    public GameObject ClockNeedle;
    public IEnumerator Step_1(float _time)
    {
        yield return new WaitForSeconds(_time * 0.66f);
        SteamVFX_1.SetActive(true);
        yield return new WaitForSeconds(_time * 0.33f);
        SteamVFX_2.SetActive(true);

        Invoke(nameof(Step_2), timeToLetUserMeasureTemparature);
    }
    #endregion

    #region Step 2 (Show Button to enable temparature measuring)
    [SerializeField] Thermometer thermometer;
    [SerializeField] GameObject _sun;
    void Step_2()
    {
        _sun.SetActive(false);
        HeaderPopup.SetActive(true);
        HeaderText.text = "Click 'MEASURE' Button and measure temparature of dark container";

        CommonButton.SetActive(true);
        CommonButton.GetComponent<Button>().onClick.RemoveAllListeners();
        CommonButton.GetComponentInChildren<TMP_Text>().text = "MEASURE";
        CommonButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            HeaderPopup.SetActive(false);
            MeasureDarkContainersTemparature();
            CommonButton.SetActive(false);
        });
    }
    void MeasureDarkContainersTemparature()
    {
        thermometer.MeasureDarkContainersTemperature(OnDarkContainerSuccess);
    }

    void OnDarkContainerSuccess()
    {
        HeaderPopup.SetActive(true);
        HeaderText.text = "Click 'MEASURE' Button and measure temparature of glass container";

        CommonButton.SetActive(true);
        CommonButton.GetComponent<Button>().onClick.RemoveAllListeners();
        CommonButton.GetComponentInChildren<TMP_Text>().text = "MEASURE";
        CommonButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            HeaderPopup.SetActive(false);
            MeasureGlassContainersTemparature();
            CommonButton.SetActive(false);
        });
    }
    void MeasureGlassContainersTemparature()
    {
        thermometer.MeasureGlassContainersTemperature(OnGlassContainerSuccess);
    }
    void OnGlassContainerSuccess()
    {
        CommonButton.SetActive(true);
        CommonButton.GetComponent<Button>().onClick.RemoveAllListeners();
        CommonButton.GetComponentInChildren<TMP_Text>().text = "Reset Activity";
        CommonButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            ResetRadiation();
            CommonButton.SetActive(false);
        });
    }
    #endregion

    #region Utils
    public void ResetRadiation()
    {
        CommonButton.gameObject.SetActive(false);
        SteamVFX_1.SetActive(false);
        SteamVFX_2.SetActive(false);
        _sun.SetActive(false);
        thermometer.ResetThermometer();
    }
    #endregion
}
