using System;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Singleton instance
    public static AudioManager Instance;

    // Enum for different sound types
    public enum SoundType
    {
        Welcome,
        Intro,
        Label,
        Activity,
        Quiz,
        Correct,
        Incorrect,
        AutotrophicPlant,
        InsectivorousPlant,
        ParasiticPlant,
        Peaplant,
        RhizobiumBacteria,
        Rootnodule,
        Saprophytes,
        intro1,
        intro2

,    }

    [System.Serializable]
    public class Sound
    {
        public SoundType soundType; // Use enum directly instead of string name
        public AudioClip clip;      // The audio clip for this sound
    }

    [System.Serializable]
    public class LanguageSoundSet
    {
        [SerializeField]
        public string languageName;    // Name of the language (e.g., "English", "Gujarati")
        [SerializeField]
        public Sound[] sounds;         // Array of sounds for this language
    }

    [Header("Language Sound Sets")]
    [SerializeField]
    private LanguageSoundSet[] languageSoundSets; // Array of sound sets for different languages

    // Dictionary to map SoundType and language to AudioClip
    private Dictionary<(SoundType, string), AudioClip> soundDict;

    // Single AudioSource for playing all sounds
    public AudioSource audioSource;

    // Current selected language (e.g., "English", "Gujarati")
    private string currentLanguage = "English";

    // Track the currently playing sound type and language
    public SoundType? currentSoundType = null;
    private string previousLanguage = "English";

    void Awake()
    {
        // Set up singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // 2D sound

        // Initialize the sound dictionary
        soundDict = new Dictionary<(SoundType, string), AudioClip>();
        InitializeSoundDictionary();
    }

    private void InitializeSoundDictionary()
    {
        foreach (var set in languageSoundSets)
        {
            if (string.IsNullOrEmpty(set.languageName))
            {
                Debug.LogError("Language name is empty in one of the LanguageSoundSets.");
                continue;
            }

            foreach (var sound in set.sounds)
            {
                soundDict[(sound.soundType, set.languageName)] = sound.clip;
            }
        }
    }

    /// <summary>
    /// Sets the current language for audio playback and switches the clip if one is playing
    /// </summary>
    /// <param name="language">The language to switch to (e.g., "English", "Gujarati")</param>
    public void SetLanguage(string language)
    {
        if (!string.IsNullOrEmpty(language))
        {
            bool languageExists = false;
            foreach (var set in languageSoundSets)
            {
                if (set.languageName == language)
                {
                    languageExists = true;
                    break;
                }
            }

            if (languageExists)
            {
                if (currentLanguage != language) // Only proceed if language is changing
                {
                    previousLanguage = currentLanguage; // Store the previous language
                    currentLanguage = language;

                    // If a sound is playing, switch to the new language version at the current time
                    if (audioSource.isPlaying && currentSoundType.HasValue)
                    {
                        float currentTime = audioSource.time; // Preserve playback position
                        var key = (currentSoundType.Value, currentLanguage);
                        if (soundDict.TryGetValue(key, out AudioClip clip) && clip != null)
                        {
                            audioSource.clip = clip;
                            audioSource.time = Mathf.Min(currentTime, clip.length); // Ensure time doesn't exceed new clip length
                            audioSource.Play();
                            Debug.Log($"Language changed to {language}, audio switched at {FormatTime(currentTime)}");
                        }
                        else
                        {
                            Debug.LogError($"Audio clip not found for Sound: {currentSoundType.Value}, Language: {currentLanguage}");
                            audioSource.Stop(); // Stop if new clip isn't found
                            currentSoundType = null;
                        }
                    }
                }
            }
            else
            {
                Debug.LogWarning($"Language '{language}' not found in sound sets. Keeping current language: {currentLanguage}");
            }
        }
        else
        {
            Debug.LogWarning("Language cannot be null or empty. Keeping current language: " + currentLanguage);
        }
    }

    /// <summary>
    /// Plays a sound in the current language
    /// </summary>
    /// <param name="sound">The type of sound to play</param>
    /// <param name="volume">Volume level (default 1f)</param>
    /// <param name="pitch">Pitch level (default 1f)</param>
    public void PlaySound(SoundType sound, float volume = 1f, float pitch = 1f)
    {
        PlaySoundInLanguage(sound, currentLanguage, volume, pitch);
    }

    /// <summary>
    /// Plays a sound in a specific language
    /// </summary>
    /// <param name="sound">The type of sound to play</param>
    /// <param name="language">The language to play the sound in (e.g., "English", "Gujarati")</param>
    /// <param name="volume">Volume level (default 1f)</param>
    /// <param name="pitch">Pitch level (default 1f)</param>
    public void PlaySoundInLanguage(SoundType sound, string language, float volume = 1f, float pitch = 1f)
    {
        var key = (sound, language);
        if (soundDict.TryGetValue(key, out AudioClip clip) && clip != null)
        {
            audioSource.Stop();
            audioSource.clip = clip;
            //audioSource.volume = volume;
            audioSource.pitch = pitch;
            audioSource.Play();

            // Update tracking variables
            currentSoundType = sound;
        }
        else
        {
            Debug.LogError($"Audio clip not found for Sound: {sound}, Language: {language}");
        }
    }

    /// <summary>
    /// Stops the currently playing audio
    /// </summary>
    public void StopCurrentAudio()
    {
        if (audioSource.isPlaying)
        {
            float currentTime = audioSource.time;
            audioSource.Stop();
            currentSoundType = null; // Clear current sound type
            Debug.Log($"Audio stopped at {FormatTime(currentTime)}");
        }
    }

    /// <summary>
    /// Mutes the audio
    /// </summary>
    public void Mute()
    {
        audioSource.volume = 0;
    }

    /// <summary>
    /// Unmutes the audio and restores volume to 1
    /// </summary>
    public void Unmute()
    {
        audioSource.volume = 1;
    }

    /// <summary>
    /// Gets the current language
    /// </summary>
    /// <returns>The current language</returns>
    public string GetCurrentLanguage()
    {
        return currentLanguage;
    }

    // Helper method to format time for debug logs
    private string FormatTime(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60f);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}