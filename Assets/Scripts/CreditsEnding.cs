using System.Collections;
using UnityEngine;

public class CreditsEnding : MonoBehaviour
{
    [SerializeField] private GameObject scrollingText;
    [SerializeField] private GameObject thankYouMessage;
    [SerializeField] private ScreenManager screenManager;
    [SerializeField, Min(0f)] private float holdSeconds = 5f;

    private bool finished;

    // Resets the credits so reopening them starts with scrolling text.
    private void OnEnable()
    {
        finished = false;

        if (scrollingText != null)
            scrollingText.SetActive(true);

        if (thankYouMessage != null)
            thankYouMessage.SetActive(false);
    }

    // Cancels the delayed return if the player leaves the credits early.
    private void OnDisable()
    {
        StopAllCoroutines();
    }

    // Replaces the finished scroll with the thank-you message and starts the return delay.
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

    // Waits in real time, then reloads the scene to return to the main menu.
    private IEnumerator ReturnToMain()
    {
        yield return new WaitForSecondsRealtime(holdSeconds);

        if (screenManager != null)
            screenManager.ReloadCurrentScene();
    }
}