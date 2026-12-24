using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuizManager : MonoBehaviour
{
    [Serializable]
    public class Question
    {
        public string questionText;
        public string[] answers;
        public string[] feedbacks;
        public int correctAnswerIndex;
        public float questionSize;
        public float[] feedBackSize;
    }
    public TMP_Text questionText;
    public TMP_Text feedbackText;
    public Button[] answerButtons;
    public Button continueButton;
    public Button submitButton;
    public Button nextButton;
    public Sprite defaultSprite;    // Default button sprite
    public Sprite selectedSprite;   // Sprite when answer is selected
    public Sprite correctSprite;    // Sprite for correct answer
    public Sprite incorrectSprite;  // Sprite for incorrect answer

    public List<Question> questions;
    private int currentQuestionIndex;
    private bool isQuizCompleted;
    private Action _onQuizCompleted;
    private int selectedAnswerIndex = -1; // Tracks the selected answer (-1 means none selected)

    public QuizResultsHandler quizResultsHandler;

    private int total = 0;
    private int correct = 0;

    public Color feedbackRedColor;
    public Color feedbackGreenColor;
    public Color labelRedColor;
    public Color labelGreenColor;

    public Color selectedColor;


    public void OnEnable()
    {
        ResetButtonStates();
        total = 0;
        correct = 0;
        currentQuestionIndex = 0;
        isQuizCompleted = false;
        quizResultsHandler.gameObject.SetActive(false);
    }

    public void Initialize(List<Question> questionList, Action OnQuizCompleted)
    {
        SetButtonsState(true);
        isQuizCompleted = false;
        _onQuizCompleted = OnQuizCompleted;
        //questions = questions;
        currentQuestionIndex = 0;
        total = 0;
        correct = 0;
        //ChangeRect(questionText.GetComponent<RectTransform>(), 0);
    //    ChangeRect(feedbackText.GetComponent<RectTransform>(), 0);
        ShowQuestion();
        continueButton.onClick.RemoveAllListeners();
        continueButton.onClick.AddListener(() =>
        {
            OnClick_NextButton();
            if (isQuizCompleted && _onQuizCompleted != null)
            {
                _onQuizCompleted.Invoke();
            }
        });
        submitButton.onClick.RemoveAllListeners();
        submitButton.onClick.AddListener(OnSubmitAnswer);
        continueButton.gameObject.SetActive(false);
        submitButton.gameObject.SetActive(false);
    }




    private void ShowQuestion()
    {
        if (currentQuestionIndex < questions.Count)
        {
            continueButton.gameObject.SetActive(false);
            submitButton.gameObject.SetActive(false);
            selectedAnswerIndex = -1; // Reset selected answer
            Question currentQuestion = questions[currentQuestionIndex];
           // ChangeRect(feedbackText.GetComponent<RectTransform>(), 0);
          //  ChangeRect(questionText.GetComponent<RectTransform>(), currentQuestion.questionSize);
            feedbackText.gameObject.SetActive(false);
            feedbackText.text = "";
        //    ChangeRect(feedbackText.GetComponent<RectTransform>(), currentQuestion.feedBackSize[0]);
            foreach (var btn in answerButtons)
            {
                RectTransform btnRectTransform = btn.GetComponent<RectTransform>();
                ChangeRect(btnRectTransform.GetComponent<RectTransform>(), 80);
                if (currentQuestionIndex == 2)
                {
                    ChangeRect(btnRectTransform.GetComponent<RectTransform>(), 100);

                }
            }

            if (currentQuestionIndex == 2)
            {
                ChangeRect(answerButtons[3].GetComponent<RectTransform>().GetComponent<RectTransform>(), 140);
            }

            questionText.text = currentQuestion.questionText;
            for (int i = 0; i < answerButtons.Length; i++)
            {
                int buttonIndex = i;
                //int sizingRatio = currentQuestion.answers[i].Length / 15;
                //FixFontSizing(answerButtons[i].GetComponentInChildren<TMP_Text>(), sizingRatio);

                answerButtons[i].GetComponentInChildren<TMP_Text>().text = currentQuestion.answers[i];
                answerButtons[i].gameObject.SetActive(true);
                answerButtons[i].GetComponent<Image>().sprite = defaultSprite; // Reset to default sprite
                answerButtons[i].GetComponent<Image>().color = Color.white;
                answerButtons[i].onClick.RemoveAllListeners();
                answerButtons[i].onClick.AddListener(() => OnAnswerSelected(buttonIndex));
            }

            feedbackText.gameObject.SetActive(false);
            
            feedbackText.text = "";
          //  if(currentQuestionIndex == 2)
              //  ChangeRect(questionText.GetComponent<RectTransform>(), 115);
        }
        else
        {
            Debug.Log("Quiz Finished");
        }
    }

    private Color HexToColor(string hex)
    {
        hex = hex.Replace("#", ""); // Remove # if present
        byte r = byte.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);
        byte g = byte.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber);
        byte b = byte.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber);
        return new Color32(r, g, b, 255); // 255 for full alpha (opaque)
    }

    void FixFontSizing(TMP_Text _text, int _sizingRatio)
    {
        if (_sizingRatio == 0) _text.fontSize = 32;
        else if (_sizingRatio == 1) _text.fontSize = 24;
        else _text.fontSize = 18;
    }

    public void OnAnswerSelected(int index)
    {
        // If an answer was previously selected, reset its sprite
        if (selectedAnswerIndex != -1 && selectedAnswerIndex != index)
        {
            answerButtons[selectedAnswerIndex].GetComponent<Image>().sprite = defaultSprite;
        }

        foreach (var btn in answerButtons)
        {
            btn.GetComponent<Image>().color = Color.white;
        }

        // Select the new answer
        selectedAnswerIndex = index;
        answerButtons[index].GetComponent<Image>().color = selectedColor;
        //answerButtons[index].GetComponent<Image>().sprite = selectedSprite;//
        submitButton.gameObject.SetActive(true); // Enable submit button
    }

    public void OnSubmitAnswer()
    {
        if (selectedAnswerIndex == -1) return; // No answer selected
        SetButtonsState(false);
        ResetButtonStates(); // Reset all buttons before applying new state

        Question currentQuestion = questions[currentQuestionIndex];
        total++;
        feedbackText.gameObject.SetActive(true);
        
        if (selectedAnswerIndex == currentQuestion.correctAnswerIndex)
        {
            feedbackText.text = currentQuestion.feedbacks[selectedAnswerIndex];
            feedbackText.color = feedbackGreenColor;
            correct++;
          //  AudioManager.Instance.PlaySound(AudioManager.SoundType.Correct);
            AudioManager3.instance.Play(5);
            answerButtons[selectedAnswerIndex].GetComponent<Image>().color = labelGreenColor; // Reset color
            answerButtons[selectedAnswerIndex].transform.GetChild(1).gameObject.SetActive(true); // Reset color
            continueButton.gameObject.SetActive(true);
            //ProceedToNextQuestion();
            SetButtonsState(false);
        }
        else
        {
            feedbackText.text = currentQuestion.feedbacks[selectedAnswerIndex];
            //ChangeRect(feedbackText.GetComponent<RectTransform>(), currentQuestion.feedBackSize[selectedAnswerIndex]);
            feedbackText.color = feedbackRedColor;
           // AudioManager.Instance.PlaySound(AudioManager.SoundType.Incorrect);
            AudioManager3.instance.Play(6);
            answerButtons[selectedAnswerIndex].GetComponent<Image>().color = labelRedColor;; // Reset color
            answerButtons[currentQuestion.correctAnswerIndex].GetComponent<Image>().color = labelGreenColor; // Reset color
            answerButtons[currentQuestion.correctAnswerIndex].transform.GetChild(1).gameObject.SetActive(true); // Reset color
            answerButtons[selectedAnswerIndex].transform.GetChild(2).gameObject.SetActive(true); // Reset color
            continueButton.gameObject.SetActive(true);
            //ProceedToNextQuestion(); // Still allow progression

            SetButtonsState(false);
        }

        float length = AudioManager3.instance.sounds[AudioManager3.instance.lastPlayedAudio].clip.length;
        StartCoroutine(WaitAndRun(() => AudioManager3.instance.StopAudioToBePlayedFromLanguageChange(), length));

        submitButton.gameObject.SetActive(false); // Hide submit button after submission
    }

    IEnumerator WaitAndRun(Action action, float _t)
    {
        yield return new WaitForSecondsRealtime(_t);
        action();
    }

    void SetButtonsState(bool isOn)
    {
        foreach (var b in answerButtons)
        {
            b.interactable = isOn;
        }
    }

    public void OnClick_NextButton()
    {
        ResetButtonStates();
        ProceedToNextQuestion(); // Still allow progression

        SetButtonsState(true);
        if (isQuizCompleted)
        {
            gameObject.SetActive(false);
        }
        else
        {
            ShowQuestion();
            SetButtonsState(true);
        }
    }

    void ResetButtonStates()
    {
        foreach (var b in answerButtons)
        {
            b.GetComponent<Image>().color = Color.white;
            b.transform.GetChild(1).gameObject.SetActive(false);
            b.transform.GetChild(2).gameObject.SetActive(false);
            // Only reset to default sprite if it hasn't been submitted as correct/incorrect
            if (b.GetComponent<Image>().sprite != correctSprite &&
                b.GetComponent<Image>().sprite != incorrectSprite)
            {
                b.GetComponent<Image>().sprite = defaultSprite;
            }
        }
        feedbackText.gameObject.SetActive(false);
    }

    public void ProceedToNextQuestion()
    {
        //nextButton.gameObject.SetActive(false);
        if (currentQuestionIndex < questions.Count - 1)
        {
            Debug.LogError("currentQuestionIndex " + currentQuestionIndex);
            currentQuestionIndex++;
        }
        else
        {
            isQuizCompleted = true;
            quizResultsHandler.gameObject.SetActive(true);
            quizResultsHandler.InitUI(total,correct);
            total = 0;
            correct = 0;
            currentQuestionIndex = 0;
            gameObject.SetActive(false);
        }
    }

    public void OnDisable()
    {
        ResetButtonStates();
        total = 0;
        correct = 0;
        currentQuestionIndex = 0;
        isQuizCompleted = false;
        //quizResultsHandler.gameObject.SetActive(false);
    }

    public void ChangeRect(RectTransform rt, float size)
    {
        rt.sizeDelta = new Vector2(rt.sizeDelta.x, size);
    }

}