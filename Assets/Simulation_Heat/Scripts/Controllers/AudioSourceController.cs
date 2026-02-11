using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AudioSourceController : MonoBehaviour
{
    [HideInInspector] public AudioSource audioSource;
    [SerializeField] private TextMeshProUGUI currentTimeText;
    [SerializeField] private TextMeshProUGUI totalTimeText;
    [SerializeField] private Slider progressSlider;

    private bool isDraggingSlider = false;
    private bool wasPlayingBeforeDrag = false;

    private void OnEnable()
    {
        if (AudioManager.Instance != null)
        {
            audioSource = AudioManager.Instance.audioSource;
            Debug.Log("OnEnable: AudioSource assigned: " + (audioSource != null ? audioSource.name : "null"));
        }
        UpdateTotalTimeText();
    }

    void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            Debug.LogWarning("Start: No AudioSource from AudioManager, local: " + (audioSource != null ? audioSource.name : "null"));
        }

        if (progressSlider == null || currentTimeText == null || totalTimeText == null)
        {
            Debug.LogError("Start: Missing UI component!");
            return;
        }

        progressSlider.minValue = 0f;
        progressSlider.maxValue = 100f;
        progressSlider.value = 0f;
        progressSlider.interactable = true;

        progressSlider.onValueChanged.RemoveAllListeners();
        progressSlider.onValueChanged.AddListener(OnSliderValueChanged);

        Debug.Log("Start: Slider listener set. Interactable: " + progressSlider.interactable);
        UpdateTotalTimeText();
    }

    void Update()
    {
        if (audioSource == null || audioSource.clip == null)
        {
            if (AudioManager.Instance != null && audioSource == null)
            {
                audioSource = AudioManager.Instance.audioSource;
                UpdateTotalTimeText();
            }
            return;
        }

        // Check if audio has naturally ended
        if (audioSource.isPlaying && audioSource.time >= audioSource.clip.length - 0.1f) // Small buffer
        {
            audioSource.Stop();
            audioSource.time = 0f; // Reset to start
            UpdateProgressUI();
            Debug.Log("Audio naturally ended and stopped");
        }

        if (!isDraggingSlider)
        {
            UpdateProgressUI();
        }
    }

    private void UpdateProgressUI()
    {
        float currentTime = audioSource.time;
        float totalTime = audioSource.clip.length;

        currentTimeText.text = FormatTime(currentTime);
        float progress = (currentTime / totalTime) * 100f;
        progressSlider.value = Mathf.Clamp(progress, 0f, 100f);
    }

    private void UpdateTotalTimeText()
    {
        if (audioSource == null || audioSource.clip == null)
        {
            totalTimeText.text = "00:00";
            progressSlider.value = 0f;
        }
        else
        {
            totalTimeText.text = FormatTime(audioSource.clip.length);
        }
    }

    private string FormatTime(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60f);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    float newestTime = 0;
    public void OnSliderValueChanged(float value)
    {
        if (audioSource == null || audioSource.clip == null)
        {
            Debug.LogWarning("Slider changed, but AudioSource or clip is null!");
            return;
        }

        float totalTime = audioSource.clip.length;
        float newTime = Mathf.Clamp((value / 100f) * totalTime, 0f, totalTime);
        newestTime = newTime;
        currentTimeText.text = FormatTime(newTime);
    }

    public void OnSliderDragStart()
    {
        if (audioSource == null || audioSource.clip == null) return;

        isDraggingSlider = true;
        wasPlayingBeforeDrag = audioSource.isPlaying;
        if (wasPlayingBeforeDrag)
        {
            audioSource.Pause(); // Pause instead of stop to maintain position
            Debug.Log("Audio paused due to slider drag start");
        }
    }

    public void OnSliderDragEnd()
    {
        if (audioSource == null || audioSource.clip == null) return;

        isDraggingSlider = false;
        audioSource.time = newestTime; // Set the new time

        // Play from the new position if it was playing before or if we want to start playback
        if (wasPlayingBeforeDrag || !audioSource.isPlaying)
        {
            audioSource.Play();
            Debug.Log("Audio playing from new position: " + FormatTime(newestTime));
        }

        UpdateProgressUI(); // Sync UI immediately
    }

    void OnDestroy()
    {
        if (progressSlider != null)
        {
            progressSlider.onValueChanged.RemoveListener(OnSliderValueChanged);
        }
    }
}