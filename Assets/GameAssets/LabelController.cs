using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class LabelController : MonoBehaviour
{
    public PlantData[] PlantDatas;

    public GameObject[] peaPlantLabel;

    public TMP_Text headingText;
    public TMP_Text descriptionText;
    public GameObject LabelDescPanel;

    private string lastSelected;

    public Dictionary<string, string> nameToDescMap = new Dictionary<string, string>()
    {
        {"Insectivorous Plant" , "Plants like the pitcher plant can make their own food through photosynthesis, but they also eat insects to get the nitrogen they need.\n."}    ,
        {"Autotrophic Plant" , "Green algae are autotrophic plants because \nthey have chlorophyll, which helps them \nmake their own food through \nphotosynthesis.\n."}    ,
        {"Parasitic Plant" , "Parasitic plants do not have chlorophyll and rely on host plants to get their food.\nCuscuta, also known as Amarbel, is a type of parasitic plant that wraps around the stem and leaves of a host plant to take nutrients from it.\n."}    ,
        {"Leaf" , "A leaf is an important part of the plant, \nusually green in colour, and helps make food \nthrough photosynthesis.\n."}    ,
        {"Pea Plant" , "A pea plant is a type of legume that has long \ngreen pods filled with edible green seeds.\n"}    ,
        {"Root Nodule" , "A root nodule is a small, round swelling \nfound on the roots of leguminous plants like \nthe pea plant. It contains Rhizobium bacteria \nthat help in fixing nitrogen from the air.\n."}    ,
        {"Root" , "The root is the part of a plant that grows \ndownward. It holds the plant firmly in place, \nabsorbs water and minerals from the soil, \nand stores food.\n."}    ,
        {"Rhizobium Bacteria" , "Rhizobium bacteria live in the root nodules \nof leguminous plants. They help convert \nnitrogen from the air into a form that plants \ncan use to grow.\n."}    ,
        {"Saprophytes" , "Saprophytes make their food by breaking \ndown dead and decaying plants and animals. \nThey release special chemicals called \nenzymes to break the matter into simple \nsubstances, which they then absorb as \nnutrients.\n\nSuch organisms with saprotrophic modes of nutrition are called saprotrophs.\n."}    ,
        //{"Rhizobium Bacteria" , "Rhizobium bacteria live in the root nodules \nof leguminous plants. They help convert \nnitrogen from the air into a form that plants \ncan use to grow.\n."}    ,
    };


    public void OnCLickLabelButton(string name)
    {
        if (lastSelected == name)
        {
            LabelDescPanel.SetActive(false);
            lastSelected = null;
        }
        else
        {

          //  headingText.GetComponent<GetTranslation>().fontStyle = FontStyles.Bold;
           // headingText.GetComponent<TMP_Text>().fontStyle = FontStyles.Bold;
            headingText.text = name;
            foreach (PlantData plant in PlantDatas)
            {
                if (plant.plantName == name)
                {
                    Debug.Log(plant.plantName);
                    Debug.Log(plant.labelTextSize);
                    descriptionText.text = plant.labelIntroduction;
                    ResizeLabel(descriptionText.gameObject ,plant.labelTextSize);
                }
            }
            LabelDescPanel.SetActive(true);
            lastSelected = name;
        }
        
    }

    public void ResizeLabel(GameObject g,float size)
    {
        RectTransform rt = g.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector3(rt.sizeDelta.x, size);
    }
    public void EnableDisablePeaPlantLabel(bool isEnable)
    {
        foreach (var plant in peaPlantLabel)
        {
            plant.SetActive(isEnable);
        }
    }

    public void OnDisable()
    {
       // EnableDisablePeaPlantLabel(false);
    }
}
