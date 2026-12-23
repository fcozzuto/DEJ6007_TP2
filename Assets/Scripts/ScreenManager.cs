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
    // Registers the screen panels and opens the main menu with gameplay controls locked.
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

    // Locks the cursor and enables camera rotation when the player clicks back into gameplay.
    void Update()
    {
        if (!menuMouseMode && Mouse.current.leftButton.wasPressedThisFrame)
        {
            mouseControls.MouseOnScreen = false;
            mouseControls.LockedRotation = false;
        }
    }

    // Plays the click sound and reloads the current scene to start again from the menu.
    public void ReloadCurrentScene()
    {
        MenuAudio.Instance?.PlayClick();

        // Reloads the active scene using its build index
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        menuMouseMode = false;
    }

    // Starts a single quit request after playing its click sound.
    public void QuitGame()
    {
        if (isQuitting)
            return;

        isQuitting = true;
        MenuAudio.Instance?.PlayClick();
        StartCoroutine(QuitAfterClick());
    }

    // Gives the click sound a short real-time delay before quitting or stopping Editor play mode.
    private IEnumerator QuitAfterClick()
    {
        yield return new WaitForSecondsRealtime(0.1f);

        Application.Quit();

        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    // Switches between gameplay and Pause without dismissing other menu screens.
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

    // Returns to the page saved by the menu navigation.
    public void returnPreviousPage()
    {
        changeMenuPage(previousMenuPage);
    }

    // Shows the requested screen and updates pause state, controls, cursor mode and music.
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

        // Music and menu sources opt out; gameplay sound effects pause with the game.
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
                
                // Keep the wave controller active; timeScale pauses its progress in menus.
                if (key != "Game")
                {
                    MenuPages.TryGetValue(key, out GameObject notPage);
                    notPage.SetActive(false);
                }
                
            }
        }
    }

    // Clears the listener pause state when this screen manager is removed.
    private void OnDestroy()
    {
        AudioListener.pause = false;
    }
}
