using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicController : MonoBehaviour
{
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip gameplayMusic;
    [SerializeField] private AudioClip creditsMusic;
    [SerializeField] private AudioClip victorySound;
    [SerializeField] private AudioClip defeatSound;

    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.5f;
    [SerializeField, Range(0f, 1f)] private float resultVolume = 0.8f;

    private AudioSource source;
    private string lastPage;
    private bool resultPlayed;

    // Prepares a non-positional music source that continues playing while gameplay audio is paused.
    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.Stop();
        source.clip = null;
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.ignoreListenerPause = true;
    }

    // Chooses menu, gameplay or credits music, or plays an ending cue once followed by silence.
    public void PlayForPage(string page, string previousPage)
    {
        if (page == "Victory" || page == "Defeat")
        {
            if (lastPage == page)
                return;

            source.Stop();
            source.clip = null;
            source.loop = false;

            if (!resultPlayed)
            {
                resultPlayed = true;
                source.volume = resultVolume;
                source.clip = page == "Victory" ? victorySound : defeatSound;

                if (source.clip != null)
                    source.Play();
            }
        }
        else
        {
            AudioClip track;

            if (page == "Credits")
                track = creditsMusic;
            else if (page == "Game" || page == "Pause" || (page == "Controls" && previousPage == "Pause"))
                track = gameplayMusic;
            else
                track = menuMusic;

            PlayMusic(track);
        }

        lastPage = page;
    }

    // Starts the requested loop without restarting a track that is already playing.
    private void PlayMusic(AudioClip track)
    {
        if (source.clip == track && source.loop && source.isPlaying)
            return;

        source.Stop();
        source.clip = track;
        source.loop = true;
        source.volume = musicVolume;

        if (track != null)
            source.Play();
    }
}