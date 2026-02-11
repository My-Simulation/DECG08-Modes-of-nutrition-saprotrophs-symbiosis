using UnityEngine;

public class ArrowMotionLeanTween : MonoBehaviour
{
    public float moveDistance = 0.5f; // Distance to oscillate
    public float moveSpeed = 1f;      // Speed of movement
    public float rotateAngle = 15f;   // Angle to rotate
    public float rotateSpeed = 1f;    // Speed of rotation
    [SerializeField] private bool useXDirection = true; // True for X, False for Y, default is X

    private void Start()
    {
        StartOscillation();
    }

    private void StartOscillation()
    {
        // Determine direction based on useXDirection
        Vector3 direction = useXDirection ? transform.right : transform.up;
        Vector3 moveTarget1 = transform.localPosition + direction * moveDistance;
        Vector3 moveTarget2 = transform.localPosition - direction * moveDistance;

        // Move in the selected direction
        LeanTween.moveLocal(gameObject, moveTarget1, moveSpeed)
            .setEase(LeanTweenType.easeInOutSine)
            .setLoopPingPong();

        // Optional: Rotate slightly (uncomment if needed)
        // LeanTween.rotateZ(gameObject, transform.eulerAngles.z + rotateAngle, rotateSpeed)
        //     .setEase(LeanTweenType.easeInOutSine)
        //     .setLoopPingPong();
    }

    // Optional: Public method to change direction at runtime
    public void SetDirection(bool isXDirection)
    {
        if (useXDirection != isXDirection)
        {
            useXDirection = isXDirection;
            LeanTween.cancel(gameObject); // Cancel existing tweens
            StartOscillation(); // Restart with new direction
        }
    }
}