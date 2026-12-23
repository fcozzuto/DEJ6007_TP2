using TMPro;
using UnityEngine;

public class WaveHUD : MonoBehaviour
{
    [Header("Permanent counter")]
    [SerializeField] private TMP_Text waveCount;

    [Header("Wave announcement")]
    [SerializeField] private GameObject announcementPanel;
    [SerializeField] private GameObject missionLabel;
    [SerializeField] private TMP_Text incomingWaveLabel;
    [SerializeField] private TMP_Text remainingTimeLabel;
    [SerializeField] private GameObject lastWaveLabel;

    [SerializeField, Min(0f)] private float announcementDuration = 5f;

    private float hideAnnouncementAt = -1f;

    // Starts with the wave announcement hidden.
    private void Awake()
    {
        HideAnnouncement();
    }

    // Hides the announcement once its gameplay-time delay has elapsed.
    private void Update()
    {
        if (hideAnnouncementAt >= 0f && Time.time >= hideAnnouncementAt)
        {
            HideAnnouncement();
        }
    }

    // Updates the permanent wave counter and shows the appropriate incoming or final-wave announcement.
    public void ShowWave(int waveNumber, int totalWaves)
    {
        hideAnnouncementAt = -1f;

        if (waveCount != null)
            waveCount.text = $"{waveNumber}/{totalWaves}";

        if (announcementPanel == null)
            return;

        bool isLastWave = waveNumber == totalWaves;

        if (missionLabel != null)
            missionLabel.SetActive(true);

        if (incomingWaveLabel != null)
        {
            incomingWaveLabel.text = $"WAVE {waveNumber} INCOMING";
            incomingWaveLabel.gameObject.SetActive(!isLastWave);
        }

        if (lastWaveLabel != null)
            lastWaveLabel.SetActive(isLastWave);

        announcementPanel.SetActive(true);
        
    }

    // Shows the preparation countdown and schedules the announcement to hide when it reaches zero.
    public void ShowWaveTimer(int remainingTime)
    {
        if (remainingTimeLabel != null)
        {
            remainingTimeLabel.text = remainingTime.ToString();
            remainingTimeLabel.gameObject.SetActive(remainingTime > 0);
        }

        if (remainingTime <= 0)
            hideAnnouncementAt = Time.time + announcementDuration;
    }

    // Hides the announcement panel and clears its pending hide time.
    public void HideAnnouncement()
    {
        hideAnnouncementAt = -1f;

        if (announcementPanel != null)
            announcementPanel.SetActive(false);
    }
}