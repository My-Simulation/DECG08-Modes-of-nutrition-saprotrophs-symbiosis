using UnityEngine;

public class Sun : MonoBehaviour
{
    public Transform target;
    public int numberOfRays = 10;
    public float spread = 1f;
    public float rayLength = 100f;
    public float animationSpeed = 1f;
    public float staggerOffset = 0.1f;

    private LineRenderer[] lineRenderers;
    private Vector2[] offsets;
    private float[] phaseOffsets;

    bool isInitialised;
    public void StartSun()
    {
        lineRenderers = new LineRenderer[numberOfRays];
        offsets = new Vector2[numberOfRays];
        phaseOffsets = new float[numberOfRays];

        for (int i = 0; i < numberOfRays; i++)
        {
            GameObject rayObj = new GameObject("Ray" + i);
            rayObj.transform.parent = transform;

            lineRenderers[i] = rayObj.AddComponent<LineRenderer>();
            lineRenderers[i].positionCount = 2;
            lineRenderers[i].useWorldSpace = true;
            lineRenderers[i].startWidth = 0.005f;
            lineRenderers[i].endWidth = 0.03f;
            lineRenderers[i].startColor = Color.yellow;
            lineRenderers[i].endColor = Color.yellow;
            lineRenderers[i].material = new Material(Shader.Find("Sprites/Default"));

            offsets[i] = Random.insideUnitCircle * spread;

            phaseOffsets[i] = i * staggerOffset;
        }
        isInitialised = true;
    }

    void Update()
    {
        if (target == null || !isInitialised) return;

        Vector3 dir = (target.position - transform.position).normalized;
        Vector3 perp1 = Vector3.Cross(dir, Vector3.up).normalized;
        if (perp1.sqrMagnitude < 0.0001f)
        {
            perp1 = Vector3.Cross(dir, Vector3.forward).normalized;
        }
        Vector3 perp2 = Vector3.Cross(dir, perp1).normalized;

        for (int i = 0; i < numberOfRays; i++)
        {
            float phase = (Time.time * animationSpeed + phaseOffsets[i]) % 1f;

            float currentLength = Mathf.Lerp(0f, rayLength, phase);

            Vector3 actualOffset = perp1 * offsets[i].x + perp2 * offsets[i].y;

            Vector3 endPosition = target.position + actualOffset;

            Vector3 direction = (endPosition - transform.position).normalized;

            lineRenderers[i].SetPosition(0, transform.position);
            lineRenderers[i].SetPosition(1, transform.position + direction * currentLength);

            float alpha = Mathf.Lerp(1f, 0f, phase > 0.8f ? (phase - 0.8f) / 0.2f : 0f);
            lineRenderers[i].startColor = new Color(1f, 1f, 0f, alpha);
            lineRenderers[i].endColor = new Color(1f, 1f, 0f, alpha);
        }
    }
}