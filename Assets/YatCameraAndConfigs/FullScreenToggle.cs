using UnityEngine;

public class FullScreenToggle : MonoBehaviour
{
    private float lastTapTime = 0f;
    private float doubleTapDelay = 0.3f;

    void Update()
    {

        // Mouse double-click (for desktop)
        if (Input.GetMouseButtonDown(0))
        {
            if (Time.time - lastTapTime < doubleTapDelay)
            {
                ToggleFullScreen();
            }

            lastTapTime = Time.time;
        }
    }

    void ToggleFullScreen()
    {
        if (!Screen.fullScreen)
        {
            Screen.fullScreen = true;
        }
    }
}
