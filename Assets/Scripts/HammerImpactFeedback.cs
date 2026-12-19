using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class HammerImpactFeedback : MonoBehaviour
{
    [SerializeField, Min(0.01f)]
    private float expandDuration = 0.75f;

    [SerializeField, Min(0f)]
    private float holdDuration = 0.5f;

    [SerializeField, Min(0.01f)]
    private float fadeDuration = 0.25f;

    [SerializeField, Min(0.01f)]
    private float ringWidth = 0.2f;

    [SerializeField]
    private Color ringColor = Color.white;

    private const int Segments = 64;

    private LineRenderer ring;
    private MaterialPropertyBlock properties;

    private float maximumRadius;
    private float elapsed;
    private bool playing;

    private void Awake()
    {
        ring = GetComponent<LineRenderer>();
        properties = new MaterialPropertyBlock();

        ring.useWorldSpace = false;
        ring.loop = true;
        ring.alignment = LineAlignment.TransformZ;
        ring.positionCount = Segments;
        ring.widthCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);
        ring.enabled = false;
    }

    public void Play(float damageRadius)
    {
        maximumRadius = Mathf.Max(0.01f, damageRadius);
        elapsed = 0f;
        playing = true;

        // The ring is drawn in local XY, then laid flat.
        transform.rotation = Quaternion.Euler(-90f, 0f, 0f);

        ring.widthMultiplier = ringWidth;
        ring.enabled = true;

        DrawRing(0.1f, 1f);
    }

    private void Update()
    {
        if (!playing)
            return;

        elapsed += Time.deltaTime;

        float expansion = Mathf.Max(0.01f, expandDuration);
        float fade = Mathf.Max(0.01f, fadeDuration);

        float progress = Mathf.Clamp01(elapsed / expansion);
        float radius = Mathf.Lerp(0.1f, maximumRadius, progress);

        float fadeStart = expansion + holdDuration;
        float opacity = 1f - Mathf.Clamp01((elapsed - fadeStart) / fade);

        DrawRing(radius, opacity);

        if (elapsed >= fadeStart + fade)
            Destroy(gameObject);
    }

    private void DrawRing(float radius, float opacity)
    {
        for (int i = 0; i < Segments; i++)
        {
            float angle = i * Mathf.PI * 2f / Segments;

            ring.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f));
        }

        Color color = ringColor;
        color.a *= opacity;

        properties.SetColor("_BaseColor", color);
        ring.SetPropertyBlock(properties);
    }
}