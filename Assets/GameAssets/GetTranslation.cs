using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;

public class GetTranslation : MonoBehaviour
{
    private TMP_Text tmpText;
    private LocalisationManager translator;
    public static HashSet<string> runtimeKeys = new HashSet<string>();
    private string lastText;
    public string translationKey;
    private TMP_FontAsset englishFont; // Cached English font
    private string lastLanguage; // Track the last applied language
    public FontStyles fontStyle;

    float fontSize;
    TMP_FontAsset originalFont;
    private MenuController menuController;
    void Start()
    {
        
        tmpText = GetComponent<TMP_Text>();
        if (tmpText == null)
        {
            Debug.LogError("No TMP_Text component found on this GameObject!", this);
            return;
        }

        // Cache the initial English font
        englishFont = tmpText.font;
        fontSize = tmpText.fontSize;
        originalFont = tmpText.font;
        Debug.Log($"Cached English font at Start: {englishFont?.name}");

        lastText = translationKey;
        AddKey(translationKey);
        fontStyle = tmpText.fontStyle;
        translator = FindObjectOfType<LocalisationManager>();
        if (translator == null)
        {
            Debug.LogError("No UniversalTranslator found in the scene!", this);
            return;
        }
        menuController = FindObjectOfType<MenuController>();
        if (menuController == null)
        {
            Debug.LogWarning("No MenuController found in the scene!");
        }
        // Set initial language and translate
        lastLanguage = translator.ActiveLanguage;
        TranslateText();
    }

    void OnDestroy()
    {
        string output = string.Join("# ", runtimeKeys.ToArray());
        Debug.Log("Unique Localization runtime keys: " + output);
    }

    private void Update()
    {
        // Check for text changes
        if (tmpText.text != lastText)
        {
            translationKey = tmpText.text;
            lastText = tmpText.text;
            AddKey(translationKey); 
            TranslateText();
        }
        // Check for language changes
        else if (translator.ActiveLanguage != lastLanguage)
        {
            TranslateText(); // Translate only when language changes
            lastLanguage = translator.ActiveLanguage;
        }
        // Translate when text changes
        // If neither text nor language changed, do nothing to preserve external font changes
    }

    void AddKey(string key)
    {
        if (!runtimeKeys.Contains(key))
        {
            runtimeKeys.Add(key);
            Debug.Log("Added new translation key: " + key);
        }
    }

    public void TranslateText()
    {
        if (tmpText != null && translator != null)
        {
            string originalText = tmpText.text;
            string translatedText = translator.GetTranslation(originalText, translator.ActiveLanguage);
            tmpText.text = translatedText;
            bool isLabelText = false;
            if (menuController != null && menuController.labelText != null)
            {
                isLabelText = menuController.labelText.Contains(tmpText);
            }
            // Only set font if the language matches our controlled languages
            switch (translator.ActiveLanguage)
            {
                case "Hindi":
                    tmpText.font = translator.HindiFont;
                    tmpText.fontStyle = FontStyles.Normal;
                      tmpText.fontStyle = fontStyle;
                    tmpText.fontSize = fontSize;
                  //  tmpText.fontStyle = originalFontStyle;
                    Debug.Log("Switched to Hindi font");
                    break;

                case "Gujarati":
                    tmpText.font = translator.GujratiFont;
                   // tmpText.fontSize = fontSize + 11;
                    tmpText.fontSize = fontSize ;
                    // AdjustFontSize();
                    //tmpText.fontStyle = FontStyles.Bold;
                    tmpText.fontStyle = fontStyle;
                    Debug.Log("Switched to Gujarati font");
                    break;

                case "English":
                    tmpText.font = originalFont;
                  //  AdjustFontSize();
                    tmpText.fontSize = fontSize;
                    tmpText.fontStyle = FontStyles.Normal;
                    tmpText.fontStyle = fontStyle;
                    Debug.Log($"Restored cached English font: {englishFont?.name}");
                    break;

                default:
                    // Do not change font for unrecognized languages, allowing external control
                    Debug.Log($"Language {translator.ActiveLanguage} not handled, keeping current font: {tmpText.font?.name}");
                    break;
            }
        }
    }

    // Public method to allow external scripts to update the cached English font
    public void SetEnglishFont(TMP_FontAsset newFont)
    {
        if (newFont != null)
        {
            englishFont = newFont;
            Debug.Log($"English font updated to: {englishFont.name}");
            if (translator.ActiveLanguage == "English")
            {
                tmpText.font = englishFont;
                tmpText.fontStyle = FontStyles.Normal;
            }
        }
    }

    private void AdjustFontSize()
    {
        if (tmpText == null) return;

        float currentFontSize = tmpText.fontSize;

        // From English to Gujarati: increase by 10
        if (lastLanguage == "English" && translator.ActiveLanguage == "Gujarati")
        {
            Debug.LogError(currentFontSize);
            tmpText.fontSize = currentFontSize + 3;
        }
        // From Gujarati to English: decrease by 10
        else if (lastLanguage == "Gujarati" && translator.ActiveLanguage == "English")
        {
            tmpText.fontSize = currentFontSize - 3;
        }

        lastLanguage = translator.ActiveLanguage;
        // Note: No change if switching between other languages (e.g., Hindi to Gujarati)
    }

}