using UnityEngine;

public class CrystalHealthDisplay : HealthDisplay
{
    [System.Serializable]
    private class CrystalPiece
    {
        public GameObject intact;
        public GameObject broken;
    }

    [SerializeField] private CrystalPiece[] pieces = new CrystalPiece[5];

    [Header("Audio clips")]
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip pieceBreakSound;
    [SerializeField] private AudioClip destructionSound;

    [Header("Audio volumes")]
    [SerializeField, Range(0f, 1f)] private float hitVolume = 0.8f;

    [SerializeField, Range(0f, 1f)] private float pieceBreakVolume = 0.8f;

    [SerializeField, Range(0f, 1f)] private float destructionVolume = 0.8f;

    [Header("Ordinary hit sounds")]
    [SerializeField, Min(0f)] private float minimumHitInterval = 0.1f;

    [SerializeField, Min(0.01f)] private float hitMinDistance = 8f;

    [SerializeField, Min(0.01f)] private float hitMaxDistance = 40f;

    private bool initialized;
    private float previousHP;
    private int previousBrokenCount;
    private float nextHitSoundTime;

    // Swaps crystal pieces at each health threshold and plays the appropriate damage sound.
    public override void SetHealth(float current, float maximum)
    {
        if (maximum <= 0f || pieces == null)
            return;

        int brokenCount = 0;

        for (int i = 0; i < pieces.Length; i++)
        {
            if (pieces[i] == null)
                continue;

            // Divide HP evenly between the pieces; the final piece breaks at zero HP.
            float breakAtHP = maximum * (pieces.Length - 1 - i) / pieces.Length;

            bool isBroken = current <= breakAtHP;

            if (isBroken)
                brokenCount++;

            if (pieces[i].intact != null)
                pieces[i].intact.SetActive(!isBroken);

            if (pieces[i].broken != null)
                pieces[i].broken.SetActive(isBroken);
        }

        // Initialization and healing must not produce damage sounds.
        if (initialized && current < previousHP)
        {
            // Play the strongest cue for this damage event.
            if (current <= 0f && previousHP > 0f)
            {
                PlayCrystalSound(destructionSound, destructionVolume, false);
            }
            else if (brokenCount > previousBrokenCount)
            {
                PlayCrystalSound(pieceBreakSound, pieceBreakVolume, false);
            }
            else if (Time.time >= nextHitSoundTime)
            {
                nextHitSoundTime = Time.time + minimumHitInterval;

                PlayCrystalSound(hitSound, hitVolume, true);
            }
        }

        previousHP = current;
        previousBrokenCount = brokenCount;
        initialized = true;
    }

    // Plays a positional hit or a map-wide break sound on a separate temporary object.
    private void PlayCrystalSound(AudioClip clip, float volume, bool positional)
    {
        if (!Application.isPlaying || clip == null)
            return;

        // Separate object so the crystal can be disabled or removed.
        GameObject audioObject = new GameObject("Crystal Audio");

        audioObject.transform.position = transform.position;

        AudioSource source = audioObject.AddComponent<AudioSource>();

        source.playOnAwake = false;
        source.loop = false;
        source.clip = clip;
        source.volume = Mathf.Clamp01(volume);

        source.spatialBlend = positional ? 1f : 0f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = hitMinDistance;
        source.maxDistance = Mathf.Max(hitMinDistance + 0.01f, hitMaxDistance);

        source.dopplerLevel = 0f;
        source.ignoreListenerPause = false;

        source.Play();

        Destroy(audioObject, clip.length);
    }
}