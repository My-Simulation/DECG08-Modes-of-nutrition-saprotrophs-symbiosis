using UnityEngine;
using UnityEngine.UI;

public class ButtonSoundHandler : MonoBehaviour
{
    [SerializeField] private int soundType; // Assign SoundType in Inspector
    public Button button;
    private bool isSoundPlaying;
    private static ButtonSoundHandler currentPlayingHandler;
    void Awake()
    {
        // Get the Button component
        button = GetComponent<Button>();
        if (button == null)
        {
            Debug.LogError("No Button component found on this GameObject!", this);
            return;
        }

        // Add listener to the button's onClick event
       // button.onClick.AddListener(ToggleSound);
    }
    void OnEnable()
    {
        // Get the Button component
        button = GetComponent<Button>();
        if (button == null)
        {
            Debug.LogError("No Button component found on this GameObject!", this);
            return;
        }

        // Add listener to the button's onClick event
     //   button.onClick.AddListener(ToggleSound);
    }
    private void Start()
    {
        button = GetComponent<Button>();
        if (button == null)
        {
            Debug.LogError("No Button component found on this GameObject!", this);
            return;
        }

        // Add listener to the button's onClick event
        //button.onClick.AddListener(ToggleSound);
    }
    //void OnDestroy()
    //{
    //    // Remove listener to prevent memory leaks
    //    if (button != null)
    //    {
    //        button.onClick.RemoveListener(PlaySound);
    //    }
    //}

    public void ToggleSound()
    {
        if (isSoundPlaying)
        {
            // Stop the sound
            AudioManager3.instance.StopAudioToBePlayedFromLanguageChange();
            Debug.Log($"Stopped sound: {soundType}");
            isSoundPlaying = false;
            currentPlayingHandler = null;
        }
        else
        {
            if (currentPlayingHandler != null && currentPlayingHandler != this)
            {
                currentPlayingHandler.isSoundPlaying = false;
            }
            // Play the sound
          //  AudioManager.Instance.PlaySound(soundType);
            AudioManager3.instance.Play(soundType);
            Debug.Log($"Played sound: {soundType}");
            isSoundPlaying = true;
            currentPlayingHandler = this;
        }
    }
}