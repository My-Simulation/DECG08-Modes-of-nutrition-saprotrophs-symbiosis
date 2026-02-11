using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class LanguageDropdown : MonoBehaviour
{
    public TMP_Dropdown dropdown;  // Assign in Inspector, or get from GetComponent in Start()
    private LocalisationManager localisationManager; // Reference to LocalisationManager

    void Start()
    {
        // Get the TMP_Dropdown component if not assigned
        if (dropdown == null)
            dropdown = GetComponent<TMP_Dropdown>();

        // Find the LocalisationManager in the scene
        localisationManager = FindObjectOfType<LocalisationManager>();
        if (localisationManager == null)
        {
            Debug.LogError("LocalisationManager not found in the scene!");
            return;
        }

        // Clear existing options
        dropdown.ClearOptions();

        // Define the list of supported languages
        List<string> options = new List<string> { "English", "Gujarati", "Hindi" };
        dropdown.AddOptions(options);

        // Set the dropdown's initial value to match the current language
        int currentLanguageIndex = options.IndexOf(localisationManager.ActiveLanguage);
        dropdown.value = currentLanguageIndex >= 0 ? currentLanguageIndex : 0; // Default to 0 if not found

        // Subscribe to the dropdown's value changed event
        dropdown.onValueChanged.AddListener(OnLanguageSelected);
    }

    // Called when the dropdown selection changes
    void OnLanguageSelected(int index)
    {
        // Get the selected language from the dropdown options
        string selectedLanguage = dropdown.options[index].text;
        
        // Update the ActiveLanguage in LocalisationManager
        localisationManager.ActiveLanguage = selectedLanguage;

        // Log the change
        Debug.Log("Language changed to: " + selectedLanguage);
    }
}