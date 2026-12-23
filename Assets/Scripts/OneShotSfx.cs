using UnityEngine;

public static class OneShotSfx
{
    // Plays a temporary positional or 2D sound that can finish after its original object is removed.
    public static void Play(AudioClip clip, Vector3 position, float volume, bool is2D = false)
    {
        if (clip == null)
            return;

        GameObject soundObject = new GameObject("OneShotSfx_" + clip.name);
        soundObject.transform.position = position;

        AudioSource source = soundObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.clip = clip;
        source.volume = Mathf.Clamp01(volume);
        source.spatialBlend = is2D ? 0f : 1f;
        source.dopplerLevel = 0f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = 12f;
        source.maxDistance = 120f;
        source.ignoreListenerPause = false;

        source.Play();
        Object.Destroy(soundObject, clip.length + 0.1f);
    }
}