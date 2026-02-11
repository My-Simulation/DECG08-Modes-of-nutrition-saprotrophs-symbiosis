using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class OnModelClick : MonoBehaviour
{
    public UnityEvent onClickEvent;

    // Detect clicks using Unity's OnMouseDown method
    private void OnMouseDown()
    {
        onClickEvent.Invoke();
        gameObject.SetActive(false);
    }
}