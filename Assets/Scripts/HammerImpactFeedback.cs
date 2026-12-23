using UnityEngine;

public class HammerImpactFeedback : MonoBehaviour
{
    [Header("Visual references")]
    [SerializeField] private MeshRenderer auraRenderer;
    [SerializeField] private ParticleSystem smoke;

    [Header("Timing")]
    [SerializeField, Min(0.01f)] private float expandDuration = 0.75f;
    [SerializeField, Min(0f)] private float holdDuration = 0.5f;
    [SerializeField, Min(0.01f)] private float fadeDuration = 0.25f;

    [Header("Appearance")]
    [SerializeField] private Color effectColor = new Color(1f, 211f / 255f, 77f / 255f, 166f / 255f);

    private MaterialPropertyBlock properties;
    private float maximumRadius;
    private float elapsed;
    private bool playing;

    // Prepares per-instance colour settings and clears the aura and smoke until the effect is used.
    private void Awake()
    {
        properties = new MaterialPropertyBlock();

        if (auraRenderer != null)
            auraRenderer.enabled = false;

        if (smoke != null)
            smoke.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    // Starts the aura and smoke using the actual Hammer damage radius.
    public void Play(float damageRadius)
    {
        if (auraRenderer == null)
        {
            Debug.LogError("Assign Aura Renderer on HammerImpactFeedback.", this);
            Destroy(gameObject);
            return;
        }

        maximumRadius = Mathf.Max(0.01f, damageRadius);
        elapsed = 0f;
        playing = true;

        auraRenderer.enabled = true;
        DrawAura(0.1f, 1f);

        if (smoke != null)
        {
            ParticleSystem.MainModule main = smoke.main;
            main.startColor = effectColor;
            smoke.Play(true);
        }
    }

    // Expands the aura, holds it at full size, then fades and removes the effect.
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

        DrawAura(radius, opacity);

        if (elapsed >= fadeStart + fade)
            Destroy(gameObject);
    }

    // Sets the aura's diameter and opacity without changing its shared material.
    private void DrawAura(float radius, float opacity)
    {
        float diameter = radius * 2f;

        auraRenderer.transform.localScale = new Vector3(diameter, diameter, 1f);

        Color color = effectColor;
        color.a *= opacity;

        properties.SetColor("_BaseColor", color);
        auraRenderer.SetPropertyBlock(properties);
    }
}