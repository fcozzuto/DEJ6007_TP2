using System.Collections.Generic;
using UnityEngine;

public class ProjectileImpactAudio : MonoBehaviour
{
    [SerializeField] private AudioClip impactSound;
    [SerializeField, Range(0f, 1f)] private float volume = 0.6f;
    [SerializeField, Min(0.01f)] private float minDistance = 8f;
    [SerializeField, Min(0.01f)] private float maxDistance = 40f;
    [SerializeField, Min(0.01f)] private float minimumImpactInterval = 0.08f;

    private float nextImpactTime;
    private const int MaximumImpactVoices = 8;
    private static readonly List<AudioSource> activeSources = new List<AudioSource>();

    // Plays a positional impact sound, limiting repeated hits and the total active impact voices.
    public void PlayImpact(Vector3 position)
    {
        if (impactSound == null || Time.time < nextImpactTime)
            return;

        nextImpactTime = Time.time + minimumImpactInterval;
        activeSources.RemoveAll(voice => voice == null || !voice.isPlaying);

        // Many gumballs may hit together. Limit audio voices, not gameplay hits.
        if (activeSources.Count >= MaximumImpactVoices)
            return;

        GameObject soundObject = new GameObject("Projectile Impact Audio");
        soundObject.transform.position = position;
        AudioSource source = soundObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.clip = impactSound;
        source.volume = volume;
        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = minDistance;
        source.maxDistance = Mathf.Max(minDistance + 0.01f, maxDistance);
        source.dopplerLevel = 0f;
        source.ignoreListenerPause = false;
        source.Play();
        activeSources.Add(source);
        Destroy(soundObject, impactSound.length);
    }
}