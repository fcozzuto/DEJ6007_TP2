using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class ScreenManager : MonoBehaviour
{
    public GameObject victoryScreen;
    public GameObject defeatScreen;
    public GameObject creditScreen;
    public GameObject mainScreen;
    public GameObject controlsScreen;
    public GameObject enemiesControl;
    public GameObject pauseScreen;
    public GameObject cameraRig;
    public GameObject player;
    [SerializeField] private MusicController musicController;
    private string currentMenuPage;
    private bool isQuitting;
    private BasicCameraOrbit mouseControls;
    private PlayerMovement playerMovement;
    public bool menuMouseMode;
    public string previousMenuPage;
    private Dictionary<string, GameObject> MenuPages = new Dictionary<string, GameObject>(){};
    private void Start()
    {
        mouseControls = cameraRig.GetComponent<BasicCameraOrbit>();
        playerMovement = player.GetComponent<PlayerMovement>();

        MenuPages.Add("Main", mainScreen);
        MenuPages.Add("Controls", controlsScreen);
        MenuPages.Add("Credits", creditScreen);
        MenuPages.Add("Victory", victoryScreen);
        MenuPages.Add("Defeat", defeatScreen);
        MenuPages.Add("Game", enemiesControl);
        MenuPages.Add("Pause", pauseScreen);

        changeMenuPage("Main");
        previousMenuPage = "Main";
    }

    void Update()
    {
        if (!menuMouseMode && Mouse.current.leftButton.wasPressedThisFrame)
        {
            mouseControls.MouseOnScreen = false;
            mouseControls.LockedRotation = false;
        }
    }

    public void ReloadCurrentScene()
    {
        MenuAudio.Instance?.PlayClick();

        // Reloads the active scene using its build index
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        menuMouseMode = false;
    }

    public void QuitGame()
    {
        if (isQuitting)
            return;

        isQuitting = true;
        MenuAudio.Instance?.PlayClick();
        StartCoroutine(QuitAfterClick());
    }

    private IEnumerator QuitAfterClick()
    {
        yield return new WaitForSecondsRealtime(0.1f);

        Application.Quit();

        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    public void TogglePause()
    {
        if (isQuitting)
            return;

        if (currentMenuPage == "Game")
        {
            previousMenuPage = "Pause";
            changeMenuPage("Pause");
        }
        else if (currentMenuPage == "Pause")
        {
            changeMenuPage("Game");
        }
    }

    public void returnPreviousPage()
    {
        changeMenuPage(previousMenuPage);
    }

    public void changeMenuPage(string wantedPage)
    {
        if (!MenuPages.ContainsKey(wantedPage))
            return;

        if (wantedPage != currentMenuPage)
        {
            bool playNavigationSound = !string.IsNullOrEmpty(currentMenuPage) && wantedPage != "Victory" && wantedPage != "Defeat";

            if (playNavigationSound)
                MenuAudio.Instance?.PlayClick();

            currentMenuPage = wantedPage;
        }

        AudioListener.pause = wantedPage != "Game";
        musicController?.PlayForPage(wantedPage, previousMenuPage);

        foreach (var key in MenuPages.Keys)
        {
            if (key == wantedPage)
            {
                if (wantedPage == "Game")
                {
                    Time.timeScale = 1.0f;
                    menuMouseMode = false;
                    mouseControls.MouseOnScreen = false;
                    mouseControls.LockedRotation = false;
                    playerMovement.LockedMvt = false;
                }
                else
                {
                    Time.timeScale = 0f;
                    menuMouseMode = true;
                    mouseControls.MouseOnScreen = true;
                    mouseControls.LockedRotation = true;
                    playerMovement.LockedMvt = true;
                }
                
                MenuPages.TryGetValue(key, out GameObject page);
                page.SetActive(true);
            }
            else
            {
                
                if (key != "Game")
                {
                    MenuPages.TryGetValue(key, out GameObject notPage);
                    notPage.SetActive(false);
                }
                
            }
        }
    }

    private void OnDestroy()
    {
        AudioListener.pause = false;
    }
}
