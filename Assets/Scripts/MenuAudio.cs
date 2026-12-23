using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MenuAudio : MonoBehaviour
{
    public static MenuAudio Instance { get; private set; }

    [SerializeField] private AudioClip hoverSound;
    [SerializeField] private AudioClip clickSound;

    [SerializeField, Range(0f, 1f)] private float hoverVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] private float clickVolume = 0.8f;

    private AudioSource source;

    // Keeps one menu sound source across scene reloads and allows it to play while paused.
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;
        source.volume = 1f;
        source.ignoreListenerPause = true;
    }

    // Plays the button hover sound.
    public void PlayHover()
    {
        if (hoverSound != null)
            source.PlayOneShot(hoverSound, hoverVolume);
    }

    // Plays the menu click or navigation sound.
    public void PlayClick()
    {
        if (clickSound != null)
            source.PlayOneShot(clickSound, clickVolume);
    }

    // Clears the shared instance only if this is the active menu sound object.
    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}