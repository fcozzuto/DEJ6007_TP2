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

    private void Awake()
    {
        HideAnnouncement();
    }

    private void Update()
    {
        if (hideAnnouncementAt >= 0f && Time.time >= hideAnnouncementAt)
        {
            HideAnnouncement();
        }
    }

    public void ShowWave(int waveNumber, int totalWaves)
    {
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

    public void ShowWaveTimer(int remainingTime)
    {
        if (remainingTimeLabel != null)
        {
            remainingTimeLabel.text = $"{remainingTime}";
            remainingTimeLabel.gameObject.SetActive(true);
        }
        if (remainingTime == 0)
        {
            remainingTimeLabel.gameObject.SetActive(false);
            hideAnnouncementAt = Time.time + announcementDuration;
        }
        
    }
    public void HideAnnouncement()
    {
        hideAnnouncementAt = -1f;

        if (announcementPanel != null)
            announcementPanel.SetActive(false);
    }
}