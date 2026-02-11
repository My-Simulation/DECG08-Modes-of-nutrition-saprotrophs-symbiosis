using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SplashScreenManager : MonoBehaviour
{
    public GameObject Logo;
    public GameObject ProgressSlider;
    public Slider slider; // Reference to the Slider component
    public TMP_Text progressText; // Reference to the text displaying percentage

    [Header("Model_1")]
    public GameObject HeatModel_1;
    public GameObject MenuPanel;
    public LeanTweenType ease;
    public float SpeedFactor;

    void Start()
    {
        HeatModel_1.SetActive(false);
        MenuPanel.SetActive(false);
        GetComponent<CanvasGroup>().alpha = 1;
        InitSplashPage();
    }

    void InitSplashPage()
    {
        StartCoroutine(UpdateProgress());
    }

    IEnumerator UpdateProgress()
    {
        float duration = 3f / SpeedFactor;
        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            float progress = Mathf.Lerp(0, 1, elapsedTime / duration);
            slider.value = progress;
            progressText.text = Mathf.RoundToInt(progress * 100) + "%"; // Show percentage
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        slider.value = 1;
        progressText.text = "100%";

        OnProgressComplete(); // Call when loading is complete
    }

    void OnProgressComplete()
    {
        gameObject.SetActive(false);
        MenuPanel.SetActive(true);
        HeatModel_1.SetActive(true);
    }
}