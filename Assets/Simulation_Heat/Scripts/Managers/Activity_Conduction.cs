using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Burst.CompilerServices;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static QuizManager;

public class Activity_Conduction : MonoBehaviour
{
    public GameObject HeaderPopup;
    public TMP_Text HeaderText;
    public void StartActivity()
    {
        //Reset everything related to this activity.
        OnClick_Step1();
    }

    #region Step 1
    [Header("Step_1")]
    public GameObject StickNailsButton;
    public void OnClick_Step1()
    {
        FindObjectOfType<MenuController>().isInPracticeMode = true;
        HeaderPopup.SetActive(true);
        HeaderText.text = $"Click the metal rod to clamp it on the stand.";
        StartCoroutine(SetFree(5, OnStep_1_Success));
    }

    private void OnStep_1_Success()
    {
        HeaderText.text = $"Stick iron nails on the rod with the help of wax.";
        StickNailsButton.SetActive(true);
        StickNailsButton.GetComponent<Button>().onClick.RemoveAllListeners();
        StickNailsButton.GetComponentInChildren<TMP_Text>().text = "Stick Nails";
        StickNailsButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            OnClick_Step2();
        });
    }
    #endregion
    #region Step 2
    public void OnClick_Step2()
    {
        StickNailsButton.SetActive(false);
        Nail[] nails = FindObjectsByType<Nail>(FindObjectsSortMode.None);
        StartCoroutine(MoveNails(nails));
    }
    IEnumerator MoveNails(Nail[] nails)
    {
        foreach(var nail in nails)
        {
            nail.Move();
            yield return new WaitForSecondsRealtime(1);
        }
        StartCoroutine(SetFree(2, OnStep_2_Success));
    }

    private void OnStep_2_Success()
    {
        HeaderText.text = $"Light burner and place it at the end of burner.";
        Arrow.SetActive(true);
    }
    #endregion
    #region Step 3
    [Header("Step 3 Assets")]
    [SerializeField] GameObject Arrow;
    [SerializeField] GameObject Fire;
    [SerializeField] GameObject Burner;
    [SerializeField] Vector3 InitialBurnerPosition;
    [SerializeField] Vector3 FinalBurnerPosition;
    [SerializeField] float TimeForBurnerMovement;
    [SerializeField] Nail[] SequentialNails;
    [SerializeField] Material heatMaterial;
    [SerializeField] GameObject rod;
    [SerializeField] float heatTravelTime;
    [SerializeField] List<Question> questions;
    public void OnClick_Step_3()
    {
        //Need to move the burner under the rod and burn the burner once the burner reaches destination
        HeaderPopup.SetActive(false);
        StartCoroutine(MoveTheBurnerAndLightIt());
    }
    IEnumerator MoveTheBurnerAndLightIt()
    {
        Vector3 startPos = InitialBurnerPosition;
        float t = 0;

        while (t < TimeForBurnerMovement)
        {
            t += Time.deltaTime;
            Burner.transform.localPosition = Vector3.Lerp(startPos, FinalBurnerPosition, t / TimeForBurnerMovement);
            yield return null;
        }
        Burner.transform.localPosition = FinalBurnerPosition;
        Fire.SetActive(true);
        //StartCoroutine(HeatRoutine());
        rod.GetComponent<Rod>().HeatTheRod(OnQuizCompleted);
    }
    IEnumerator HeatRoutine()
    {
        Material newmat = heatMaterial;
        newmat.SetFloat("_HeatProgress", 1);
        newmat.SetVector("_HeatDirection", new Vector4(0, 1, 0, 0));

        rod.GetComponent<MeshRenderer>().material = newmat;
        float elapsedTime = 0f;
        while (elapsedTime < 1f)
        {
            Color newColor = Color.Lerp(Color.black, Color.red, elapsedTime / 1f); // Smooth transition
            newmat.SetColor("_HeatColor", newColor);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        newmat.SetColor("_HeatColor", Color.red); // Ensure final value is set
        elapsedTime = 0f;
        while (elapsedTime < heatTravelTime)
        {
            float progress = 1f - (elapsedTime / heatTravelTime); // Reverse normalize
            newmat.SetFloat("_HeatProgress", progress);
            if(progress < 0.45f)
            {
                SequentialNails[4].ReverseMove();
            }
            else if(progress < .52f)
            {
                SequentialNails[3].ReverseMove();
            }
            else if (progress < .58f)
            {
                SequentialNails[2].ReverseMove();
            }
            else if (progress < .64f)
            {
                SequentialNails[1].ReverseMove();
            }
            else if (progress < .70f)
            {
                SequentialNails[0].ReverseMove();
            }
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        newmat.SetFloat("_HeatProgress", 0f);
        yield return new WaitForSeconds(0.5f);

        //Storyboard don't have in-between quizzes
        //GameManager.instance.QuizPanel.SetActive(true);
        //GameManager.instance.QuizPanel.GetComponent<QuizManager>().Initialize(questions, OnQuizCompleted);

        OnQuizCompleted();
    }
    void OnQuizCompleted()
    {
        //Let's proceed with next simulation in conduction
        Start_Step_4();
    }
    #endregion
    #region Step 4
    [Header("Models")]
    public GameObject MainModel;
    public GameObject DL;
    public GameObject SubModel_1;
    public GameObject SubModel_2;
    public Transform CamFocusPoint;

    public void Start_Step_4()
    {
        CameraController.instance.model = CamFocusPoint;
        MoveMainModelInSide(10000);
        Nail[] nails = FindObjectsByType<Nail>(FindObjectsSortMode.InstanceID);
        foreach(var n in nails)
        {
            n.InitialiseNail();
        }
        GameManager.instance.GoodConductorsTab.SetActive(true);
        GameManager.instance.BadConductorsTab.SetActive(true);

        SubModel_1.SetActive(true);
        SubModel_2.SetActive(true);

        HeaderPopup.SetActive(true);
        HeaderText.text = $"Please different materials to compare heat conduction.";
    }
    public void CheckMaterialsSetting()
    {
        Subactivity_Conduction[] subactivity_Conductions = FindObjectsByType<Subactivity_Conduction>(FindObjectsSortMode.None);
        bool canStart = true;
        foreach(var s in subactivity_Conductions)
        {
            if(!s.isMaterialSet)
            {
                canStart = false;
            }
        }

        if(canStart)
        {
            HeaderPopup.SetActive(true);
            HeaderText.text = $"Click 'Light Burners' Button to start activity.";

            StickNailsButton.SetActive(true);
            StickNailsButton.GetComponent<Button>().onClick.RemoveAllListeners();
            StickNailsButton.GetComponentInChildren<TMP_Text>().text = "Light Burners";
            StickNailsButton.GetComponent<Button>().onClick.AddListener(() =>
            {
                OnClickLightBurners();
                HeaderPopup.SetActive(false);
            });
        }
    }
    [Header("Burners")]
    public GameObject Fire_1;
    public GameObject Fire_2;
    void OnClickLightBurners()
    {
        Fire_1.SetActive(true);
        Fire_2.SetActive(true);
        StickNailsButton.SetActive(false);
        StartBothSubActivity();
    }
    void StartBothSubActivity()
    {
        Subactivity_Conduction[] subactivity_Conductions = FindObjectsByType<Subactivity_Conduction>(FindObjectsSortMode.None);
        foreach (var s in subactivity_Conductions)
        {
            s.StartConduction();
        }
    }
    public bool isMadeInvisible;
    public void MoveMainModelInSide(int xUnits)
    {
        if(xUnits > 0)
        {
            isMadeInvisible = true;
            DL.SetActive(false);
        }
        else
        {
            isMadeInvisible = false;
            DL.SetActive(true);
        }
        MainModel.transform.localPosition += Vector3.right * xUnits;
    }
    public void SetHeatSuccessAfterTSeconds(int _time)
    {
        StickNailsButton.SetActive(true);
        StickNailsButton.GetComponent<Button>().onClick.RemoveAllListeners();
        StickNailsButton.GetComponentInChildren<TMP_Text>().text = "Molecular View";
        StickNailsButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            Switch();
        });
        Invoke(nameof(EnableResetButtonOnHeatSuccess), _time);
    }
    void EnableResetButtonOnHeatSuccess()
    {
        StickNailsButton.SetActive(true);
        StickNailsButton.GetComponent<Button>().onClick.RemoveAllListeners();
        StickNailsButton.GetComponentInChildren<TMP_Text>().text = "Reset Activity";
        StickNailsButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            Reset_Subactivity();
        });
    }
    public Subactivity_Conduction[] _Conductions;
    void Reset_Subactivity()
    {
        if(!_Conductions[0].gameObject.activeInHierarchy)
        {
            _Conductions[0].gameObject.SetActive(true);
            _Conductions[0].ResetThis();
            _Conductions[0].gameObject.SetActive(true);
        }
        else
        {
            _Conductions[0].ResetThis();
        }
        if (!_Conductions[1].gameObject.activeInHierarchy)
        {
            _Conductions[1].gameObject.SetActive(true);
            _Conductions[1].ResetThis();
            _Conductions[1].gameObject.SetActive(true);
        }
        else
        {
            _Conductions[1].ResetThis();
        }
        StickNailsButton.SetActive(false);
        Fire_1.SetActive(false);
        Fire_2.SetActive(false);
        Start_Step_4();
        if(isMolecularView)
        {
            Switch();
        }
    }
    #endregion

    #region Molecular Section
    public bool isMolecularView;
    public GameObject MolecularTube_1;
    public GameObject MolecularTube_2;
    public GameObject SolidTube_1;
    public GameObject SolidTube_2;

    public void Switch()
    {
        if(isMolecularView)
        {
            isMolecularView = false;
            SolidTube_1.GetComponent<MeshRenderer>().enabled = true;
            SolidTube_2.GetComponent<MeshRenderer>().enabled = true;
            MolecularTube_1.SetActive(false);
            MolecularTube_2.SetActive(false);
        }
        else
        {
            isMolecularView = true;
            SolidTube_1.GetComponent<MeshRenderer>().enabled = false;
            SolidTube_2.GetComponent<MeshRenderer>().enabled = false;
            MolecularTube_1.SetActive(true);
            MolecularTube_2.SetActive(true);

        }
    }
    #endregion
    #region Utility
    IEnumerator SetFree(float t, Action callback)
    {
        yield return new WaitForSeconds(t);
        callback.Invoke();
    }

    public void ResetConductionActivity()
    {
        //Ever reseting means we are out of activity
        FindObjectOfType<MenuController>().isInPracticeMode = false;
        HeaderPopup.SetActive(false);
        Fire.SetActive(false);
        Burner.transform.localPosition = InitialBurnerPosition;
        rod.transform.localPosition = rod.GetComponent<Rod>().InitialPosition;
        rod.GetComponent<MeshRenderer>().material = rod.GetComponent<Rod>().InitialMaterial;
        rod.GetComponent<Rod>().isClicked = false;
    }
    #endregion
}
