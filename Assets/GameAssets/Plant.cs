using UnityEngine;

public class Plant : MonoBehaviour
{
    public PlantData data;
    [HideInInspector]
    public Vector3 originalPosition;
    public PlantActivityController controller;
    public Vector3 targetOffset; 

    private void Start()
    {
        originalPosition = transform.position;
        //controller = FindObjectOfType<PlantActivityController>();
    }

    private void OnMouseDown()
    {
        Debug.Log("OnMouseDown");
        if (MenuController.instance.gameState == GameState.Activity)
        {
            controller.OnPlantClicked(this);
            Debug.LogError(transform.name);
        }
    }
}