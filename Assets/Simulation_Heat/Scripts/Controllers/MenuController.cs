using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.PlayerLoop;
using UnityEngine.UI;
using static QuizManager;

public class MenuController : MonoBehaviour
{
    #region Singleton
    public static MenuController instance;
    #endregion

    #region Unity Essentials
    [Header("Core Assets")]
    public bool isInPracticeMode;
    [SerializeField] Sprite[] ButtonSprites;
    [SerializeField] GameObject _allButtonsHolder;
    [SerializeField] GameObject _allTabsHolder;
    [SerializeField] private Sprite[] _menuButtons;

    private CameraController cameraController;


    [SerializeField] private GameObject Panel;

    public GameState gameState;

    private void Start()
    {
        _menuButton.onClick.AddListener(OnClick_MenuButton);
        cameraController = FindAnyObjectByType<CameraController>();
        
       // _labelButton.onClick.AddListener(OnClick_LabelButton);
        _introductionButton.onClick.AddListener(OnClick_IntroductionButton);
        ResetLabelOnClick();
        gameState = GameState.None;
        OnClick_AudioButton();
    }

    public void CallWelcomeAudio()
    {
          Invoke("CallAudioAfter1Sec",1f);
    }

    public void CallAudioAfter1Sec()
    {
       // AudioManager.Instance.PlaySound(AudioManager.SoundType.Welcome);
        AudioManager3.instance.Play(0);
    }
    public TMP_Text[] labelText;

    private void Update()
    {
        // if(isInPracticeMode)
        // {
        //     _allTabsHolder.SetActive(false);
        // }
        // else
        // {
        //     _allTabsHolder.SetActive(true);
        // }
    }
    #endregion

    #region Menu Button Handling
    [Header("Menu Button")]
    [SerializeField] Button _menuButton;
    [SerializeField] Sprite[] _menuButtonSprites;
    [SerializeField] GameObject _menuPanel;

    private int _menuButtonState;
    private Vector3 originalScale;

    public LocalisationManager _LocalisationManager;
    public TMP_FontAsset lightFont;
    public TMP_FontAsset boldFont;

    private void Awake()
    {
        instance = this;
        originalScale = _menuPanel.transform.localScale;
        //_menuPanel.transform.localScale = Vector3.zero;
        _menuPanel.SetActive(false);
        ChangeVisibilityOfLabels(false);
    }

    public bool isInteractable;

    public void OnClick_MenuButton()
    {
        
        // Button click effect
        // LeanTween.scale(_menuButton.gameObject, Vector3.one * 0.9f, 0.1f).setEaseInOutQuad()
        //     .setOnComplete(() => LeanTween.scale(_menuButton.gameObject, Vector3.one, 0.1f).setEaseInOutQuad());

        if (_menuButtonState == 0)
        {
            Panel.SetActive(true);
            _menuPanel.SetActive(true);
            //_menuPanel.transform.localScale = Vector3.zero;
            // LeanTween.scaleX(_menuPanel, originalScale.x * 1f, 0.65f).setEaseOutBounce();
            // LeanTween.scaleY(_menuPanel, originalScale.y * 1f, 0.8f).setEaseOutBounce();
            _menuButtonState = 1;
            isInteractable = true;
        }
        else
        {
            // LeanTween.scale(_menuPanel, Vector3.zero, 0.35f).setEaseInOutQuad()
            //     .setOnComplete(() => _menuPanel.SetActive(false));
            _menuPanel.SetActive(false);
            Panel.SetActive(false);
            _menuButtonState = 0;
            isInteractable = false;
        }
        _menuButton.GetComponent<Image>().sprite = _menuButtonSprites[_menuButtonState];
    }
    #endregion

    #region Labels Button Handling
    [Header("Labels Button")]
    [SerializeField] Button _labelButton;
    public GameObject _conductionLabels;
    public GameObject _convectionLabels;
    public GameObject _radiationLabels;
    public GameObject _commonButton;
    [SerializeField] Color GreyishTextColor;
    private int LabelIndex = 0;
    public bool IsLabelsOn;
    public void OnClick_LabelButton()
    {
        if(LabelIndex == 0)
        {
            LabelIndex = 1;
            _labelButton.GetComponent<Image>().sprite = ButtonSprites[LabelIndex];
            _labelButton.GetComponentInChildren<TMP_Text>().color = Color.white;
            //SetLabels(true);
        }
        else
        {
            LabelIndex = 0;
            _labelButton.GetComponent<Image>().sprite = ButtonSprites[LabelIndex];
            _labelButton.GetComponentInChildren<TMP_Text>().color = GreyishTextColor;
            //SetLabels(false);
        }
        ResetAllButtonsVisual();
        UpdateButtonFonts(_labelButton);
    }
    void SetLabels(bool isOn)
    {
        IsLabelsOn = isOn;
        TurnOffAllLabels();
        _commonButton.SetActive(false);
        if (isOn)
        {
            GameManager.instance.TurnOffAll();
            GameManager.instance.GoodConductorsTab.SetActive(false);
            GameManager.instance.BadConductorsTab.SetActive(false);
            if(StateManager.instance.ActiveState == StateManager.GameState.Conduction)
            {
                GameManager.instance.Conduction_Activity_GO.SetActive(true);
                if(GameManager.instance.Conduction_Activity_GO.transform.GetComponentInChildren<Activity_Conduction>().isMadeInvisible)
                {
                    GameManager.instance.Conduction_Activity_GO.GetComponentInChildren<Activity_Conduction>().MoveMainModelInSide(-10000);
                }
                CameraController.instance.model = GameManager.instance.Conduction_Activity_GO.transform;
                FindObjectOfType<Activity_Conduction>().ResetConductionActivity();
                GameManager.instance.Conduction_Activity_GO.transform.localPosition = new Vector3(-9, 0, 0);
                _conductionLabels.SetActive(true);
            }
            else if(StateManager.instance.ActiveState == StateManager.GameState.Convection)
            {
                GameManager.instance.Convection_Activity_GO.SetActive(true);
                _convectionLabels.SetActive(true);
                CameraController.instance.model = GameManager.instance.Convection_Activity_GO.transform;
            }
            else if(StateManager.instance.ActiveState == StateManager.GameState.Radiation)
            {
                GameManager.instance.Radiation_Activity_GO.SetActive(true);
                CameraController.instance.model = GameManager.instance.Radiation_Activity_GO.transform;
                _radiationLabels.SetActive(true);
            }
        }
        else
        {
            TurnOffAllLabels();
        }
    }
    public void TurnOffAllLabels()
    {
       // _conductionLabels.SetActive(false);
       // _convectionLabels.SetActive(false);
       // _radiationLabels.SetActive(false);
    }
    #endregion

    #region Introduction Button Handling
    [Header("Introduction Button")]
    [SerializeField] Button _introductionButton;
    [SerializeField] GameObject _introductionPanel;
    [SerializeField] private TMP_Text _introductionHeadingText;
    [SerializeField] private TMP_Text _introductionText;
    private int _introductionIndex = 0;
    [TextArea] [SerializeField] private string _introHeadingText1;
    [TextArea] [SerializeField] private string _introText1;
    [TextArea] [SerializeField] private string _introHeadingText2;
    [TextArea] [SerializeField] private string _introText2;

    public GameObject PeaPlant;
    Coroutine cr;
    public void OnClick_IntroductionButton()
    {
        // AudioManager.Instance.PlaySound(AudioManager.SoundType.Intro);
      cr =  StartCoroutine(PlayAudioSequence());
        ClosePanels();
        ResetMenuOptionSPrite();
        SelectMenuOption(0);
        ChangeVisibilityOfLabels(false);
        _introductionIndex = 0;
        gameState = GameState.Introduction;
        ResetLabelOnClick();
        OnClick_MenuButton();
        _introductionPanel.SetActive(true);
        SetIntroductionText();
        //_introductionPanel.transform.localScale = Vector3.zero;
        // LeanTween.scaleX(_introductionPanel, originalScale.x * 1f, 0.35f).setEaseOutBounce();
        // LeanTween.scaleY(_introductionPanel, originalScale.y * 1f, 0.4f).setEaseOutBounce();
    }

    public void SetIntroductionText()
    {
        if (_introductionIndex == 0)
        {
            _introductionText.text = "● <indent=2em><b>Nutrition</b> is the process of getting food.</indent><br>● <indent=2em>Plants get their food mainly through two modes of nutrition: <b>autotrophic</b> and <b>heterotrophic nutrition</b>.</indent><br><br>● <indent=2em><b>Autotrophic Nutrition:</b></indent><br><indent=2em>This type of nutrition is found in most green plants, including green algae. In this mode, plants make their food through a process called <b>photosynthesis</b>. During photosynthesis, plants use carbon dioxide, water, sunlight, and chlorophyll to prepare food and release oxygen. Plants that can do this are called <b>autotrophic plants</b>.</indent><br><br>● <indent=2em><b>Heterotrophic Nutrition:</b></indent><br><indent=2em>In this mode, plants cannot make their own food because they do not have chlorophyll, so they can’t perform photosynthesis. These plants depend on other plants to get their food. Plants that rely on others for food are known as <b>heterotrophic plants</b>.</indent><br><br>● <indent=2em>Some plants can make their own food through photosynthesis, but they also eat insects to get the nitrogen they need. These plants are called <b>insectivorous plants</b>.</indent>";
            _introductionHeadingText.text = _introHeadingText1;
        }
        else
        {
            _introductionText.text = "● <indent=2em>Plants absorb minerals and nutrients from the soil for their growth and development.</indent><br>● <indent=2em>Over time, the soil loses nutrients, which need to be replaced.</indent><br>● <indent=2em>Nitrogen is an important nutrient because it helps make proteins and genetic material in plants.</indent><br>● <indent=2em>Nutrients like nitrogen can be replenished using fertilisers (chemicals added to the soil).</indent><br>● <indent=2em>Nitrogen can also be replenished naturally through a process called biological nitrogen fixation.</indent><br>● <indent=2em>Rhizobium bacteria in the root nodules of leguminous plants help with nitrogen fixation.</indent><br>● <indent=2em>These bacteria convert nitrogen from the air into forms that plants can easily use.</indent><br>● <indent=2em>The relationship between Rhizobium bacteria and leguminous plants is called symbiosis.</indent><br>";
            _introductionHeadingText.text = _introHeadingText2;
        }
    }
    private IEnumerator PlayAudioSequence()
    {
        // Play Intro audio
     //   AudioManager.Instance.PlaySound(AudioManager.SoundType.Intro);
        AudioManager3.instance.Play(1);

        // Wait until the Intro audio finishes
        AudioManager3.Sound sound = AudioManager3.instance.sounds[1];
        if (sound == null || sound.source == null)
        {
            Debug.LogWarning("Audio at index 2 not found or has no AudioSource!");
            yield break;
        }
        while (sound.source.isPlaying)
        {
            yield return null; // Wait for the next frame
        }

        // After Intro audio finishes, play Intro1 audio
        //  AudioManager.Instance.PlaySound(AudioManager.SoundType.intro1);
        AudioManager3.instance.Play(14);
        AudioManager3.Sound sound1 = AudioManager3.instance.sounds[14];
        if (sound1 == null || sound1.source == null)
        {
            Debug.LogWarning("Audio at index 2 not found or has no AudioSource!");
            yield break;
        }
        while (sound1.source.isPlaying)
        {
            yield return null; // Wait for the next frame
        }
        //  AudioManager.Instance.PlaySound(AudioManager.SoundType.intro2);
        AudioManager3.instance.Play(15);

    }

    public void ContinueIntroductionBtn()
    {
        if (_introductionIndex >= 1)
        {
              _introductionPanel.SetActive(false);
            //    AudioManager.Instance.StopCurrentAudio();
            AudioManager3.instance.StopAudioToBePlayedFromLanguageChange();

              _introductionIndex = 0;
        }

        _introductionIndex++;
        SetIntroductionText();
        ResetMenuOptionSPrite();
        StopCoroutine(cr);
        ResetAllButtonsVisual();
       

    }


    #endregion

    #region Quiz Button Handling

    [Header("Quiz Section")]
    public Button QuizButton;
    public List<Question> questions;
    public void OnClick_QuizButton()
    {
        ClosePanels();
     //   AudioManager.Instance.PlaySound(AudioManager.SoundType.Quiz);
        AudioManager3.instance.Play(4);
        ResetMenuOptionSPrite();
        SelectMenuOption(3);
        ChangeVisibilityOfLabels(false);
        gameState = GameState.Quiz;
        ResetLabelOnClick();
        GameManager.instance.QuizPanel.SetActive(true);
        TurnOffAllLabels();

        //Everything is all set now start the quiz
        GameManager.instance.QuizPanel.GetComponent<QuizManager>().Initialize(questions,null);
        ResetAllButtonsVisual();
        UpdateButtonFonts(_quizButton);
    }
    #endregion

    #region LabelActivity

    public PlantData[] PlantDatas;

    public GameObject[] peaplantLabel;

    [Header("LabelsButtons")] 
    public Button[] labelButtons;

    public LabelController LabelController;

    public void OnClickLabelActivity()
    {
        ClosePanels();
      //  AudioManager.Instance.PlaySound(AudioManager.SoundType.Label);
        AudioManager3.instance.Play(2);
        ResetMenuOptionSPrite();
        SelectMenuOption(1);
        ChangeVisibilityOfLabels(true);
        //LabelController.gameObject.SetActive(true);
        gameState = GameState.Labels;
        ResetLabelOnClick();
        foreach (var btn in labelButtons)
        {
            btn.onClick.AddListener((() =>
            {
                LabelController.OnCLickLabelButton(btn.name);
            }));
        }
        ResetAllButtonsVisual();
        UpdateButtonFonts(_labelButton);
    }


    #endregion

    public GameObject[] labelHolderPlant;

    #region PlantActivity

    public GameObject PlantActivityPanel;
    public CameraController CameraController;

    public void OnClick_PlantActivity()
    {
        ClosePanels();
       // AudioManager.Instance.PlaySound(AudioManager.SoundType.Activity);
        AudioManager3.instance.Play(3);
        ResetMenuOptionSPrite();
        SelectMenuOption(2);
        gameState = GameState.Activity;
        ResetLabelOnClick();
        ChangeVisibilityOfLabels(false);
        //CameraController.enabled = false;
        PlantActivityPanel.gameObject.SetActive(true);
        ResetAllButtonsVisual();
        UpdateButtonFonts(_practiceButton);
    }

    #endregion


    public void ChangeVisibilityOfLabels(bool isEnabled)
    {
        for (int i = 0; i < labelHolderPlant.Length;i++)
        {
            labelHolderPlant[i].gameObject.SetActive(isEnabled);
        }
    }

    public void ResetLabelOnClick()
    {
        foreach (var btn in labelButtons)
        {
            btn.onClick.RemoveAllListeners();

            btn.onClick.AddListener((() =>
            {
                btn.GetComponentInParent<Focus>().OnClickFocusButton();
            }));
        }
    }
    
    public void ResetMenuOptionSPrite()
    {
        for (int i = 0; i < _menuPanel.transform.childCount; i++)
        {
            var obj = _menuPanel.transform.GetChild(i);
            obj.GetComponent<Image>().sprite = ButtonSprites[0];

            obj.transform.GetComponentInChildren<TMP_Text>().fontStyle = FontStyles.Normal;
          //  obj.transform.GetComponentInChildren<GetTranslation>().fontStyle = FontStyles.Normal;
        }
    }

    public void SelectMenuOption(int i)
    {
        _menuPanel.transform.GetChild(i).GetComponent<Image>().sprite = ButtonSprites[1];
      //  _menuPanel.transform.GetChild(i).transform.GetComponentInChildren<TMP_Text>().fontStyle = FontStyles.Bold;
      //  _menuPanel.transform.GetChild(i).transform.GetComponentInChildren<GetTranslation>().fontStyle = FontStyles.Bold;
    }


    public void ClosePanels()
    {
        ResetCamera();
        _introductionPanel.SetActive(false);
        GameManager.instance.QuizPanel.SetActive(false);
        PlantActivityPanel.gameObject.SetActive(false);
        LabelController.gameObject.SetActive(false);
    }

    public void ResetCamera()
    {
        TipsManager.instance.ResetAllLabels();
        foreach (var plant in MenuController.instance.peaplantLabel)
        {
            plant.SetActive(false);
        }
       // cameraController.ResetFocus();
        Ykt_CameraMovement.Instance.ResetToDefault();
    }

    [Header("English Fonts")]
    public TMP_FontAsset EnglishRegular;
    public TMP_FontAsset EnglishBold;

    [Header("Hindi/Marathi Fonts")]
    public TMP_FontAsset DevanagariRegular;
    public TMP_FontAsset DevanagariBold;

    [Header("Gujarati Fonts")]
    public TMP_FontAsset GujaratiRegular;
    public TMP_FontAsset GujaratiBold;

    [Header("Telugu Fonts")]
    public TMP_FontAsset TeluguRegular;
    public TMP_FontAsset TeluguBold;

    void GetFontsByLanguage(out TMP_FontAsset normalFont, out TMP_FontAsset boldFont)
    {
        string lang = LocalizationManager.instance.ActiveLanguage;

        switch (lang)
        {
            case "English":
                normalFont = EnglishRegular;
                boldFont = EnglishBold;
                break;

            case "Hindi":
            case "Marathi":
                normalFont = DevanagariRegular;
                boldFont = DevanagariBold;
                break;

            case "Gujarati":
                normalFont = GujaratiRegular;
                boldFont = GujaratiBold;
                break;

            case "Telugu":
                normalFont = TeluguRegular;
                boldFont = TeluguBold;
                break;

            default:
                normalFont = EnglishRegular;
                boldFont = EnglishBold;
                break;
        }
    }


    public UnityEvent<bool> OnClickLabel;
    public Button _quizButton;
     public Button _practiceButton;

    private Button currentSelectedButton;
    void UpdateButtonFonts(Button clickedButton)
    {
        GetFontsByLanguage(out TMP_FontAsset normalFont, out TMP_FontAsset boldFont);

        // Introduction always normal
        _introductionButton.transform.GetChild(0)
            .GetComponent<TMP_Text>().font = normalFont;

        if (clickedButton == _introductionButton)
        {
            currentSelectedButton = null;
            ResetAllButtonsVisual();
            return;
        }

        currentSelectedButton = clickedButton;

        Button[] selectableButtons =
        {
        _quizButton,
        _labelButton,
        _practiceButton,
       // _activityButton,
        //_dragAndDrop,
        //_observation,
     //   _summaryButton
     _introductionButton,
    };

        // All normal first
        foreach (Button btn in selectableButtons)
        {
            btn.image.sprite = ButtonSprites[0];
            btn.transform.GetChild(0)
                .GetComponent<TMP_Text>().font = normalFont;
        }

        // Selected Bold
        if (currentSelectedButton != null)
        {
            currentSelectedButton.image.sprite = ButtonSprites[1];
            currentSelectedButton.transform.GetChild(0)
                .GetComponent<TMP_Text>().font = boldFont;
        }
    }


    void ResetAllButtonsVisual()
    {
        GetFontsByLanguage(out TMP_FontAsset normalFont, out _);

        Button[] allButtons =
        {
        _quizButton,
        _labelButton,
        _practiceButton,
       // _activityButton,
      //  _dragAndDrop,
       // _observation,
     //   _summaryButton
     _introductionButton,
    };

        foreach (Button btn in allButtons)
        {
            btn.image.sprite = ButtonSprites[0];
            btn.transform.GetChild(0)
                .GetComponent<TMP_Text>().font = normalFont;
        }
    }



    public void OnLanguageChanged()
    {
        UpdateButtonFonts(currentSelectedButton);
    }


    #region AudioButton Handling
    public Sprite[] AudioSprites;
    public Button _audioButton;
    public Slider _audioSlider;
    bool isMute;
    //public GameObject audioController;

    public void OnClick_AudioButton()
    {
        if (isMute)
        {
            _audioButton.GetComponent<Image>().sprite = AudioSprites[0];
            AudioManager3.instance.Unmute();
            _audioSlider.interactable = true;
            isMute = false;
            AudioManager3.instance.Play(AudioManager3.instance.audioIndex);
            // _audioButton.GetComponent<Hover>().enabled = true;
        }
        else
        {
            _audioButton.GetComponent<Image>().sprite = AudioSprites[1];
            _audioSlider.interactable = false;
            AudioManager3.instance.Mute();
            isMute = true;
            _audioButton.GetComponent<Hover>().enabled = false;
        }
    }
    #endregion

}


public enum GameState
{
    None,
    Introduction,
    Labels,
    Activity,
    Quiz
}
