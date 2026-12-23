using System.Collections;
using UnityEngine;

public class CreditsEnding : MonoBehaviour
{
    [SerializeField] private GameObject scrollingText;
    [SerializeField] private GameObject thankYouMessage;
    [SerializeField] private ScreenManager screenManager;
    [SerializeField, Min(0f)] private float holdSeconds = 5f;

    private bool finished;

    private void OnEnable()
    {
        finished = false;

        if (scrollingText != null)
            scrollingText.SetActive(true);

        if (thankYouMessage != null)
            thankYouMessage.SetActive(false);
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    public void CreditsFinished()
    {
        if (finished)
            return;

        finished = true;

        if (scrollingText != null)
            scrollingText.SetActive(false);

        if (thankYouMessage != null)
            thankYouMessage.SetActive(true);

        StartCoroutine(ReturnToMain());
    }

    private IEnumerator ReturnToMain()
    {
        yield return new WaitForSecondsRealtime(holdSeconds);

        if (screenManager != null)
            screenManager.ReloadCurrentScene();
    }
}