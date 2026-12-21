using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ScreenManager : MonoBehaviour
{
    public GameObject victoryScreen;
    public GameObject defeatScreen;
    public GameObject creditScreen;
    public GameObject mainScreen;
    public GameObject controlsScreen;
    public GameObject enemiesControl;
    public GameObject cameraRig;
    public GameObject player;
    private BasicCameraOrbit mouseControls;
    private PlayerMovement playerMovement;
    private bool menuMouseMode;
    private string menuPage;
    private string previousMenuPage;
    private Dictionary<string, GameObject> MenuPages = new Dictionary<string, GameObject>(){};
    private void Start()
    {
        mouseControls = cameraRig.GetComponent<BasicCameraOrbit>();
        playerMovement = player.GetComponent<PlayerMovement>();
        //mouseControls.LockedRotation = true;
        //playerMovement.LockedMvt = true;
        
        //mouseControls.MouseOnScreen = false;
        //menuMouseMode = false;


        //menuPage = "Main";
        //previousMenuPage = "Main";

        MenuPages.Add("Main", mainScreen);
        MenuPages.Add("Controls", controlsScreen);
        MenuPages.Add("Credits", creditScreen);
        MenuPages.Add("Victory", victoryScreen);
        MenuPages.Add("Defeat", defeatScreen);
        MenuPages.Add("Game", enemiesControl);

        changeMenuPage("Main");
    }

    void Update()
    {
        if (!menuMouseMode && Mouse.current.leftButton.wasPressedThisFrame)
        {
            mouseControls.MouseOnScreen = false;
            mouseControls.LockedRotation = false;
        }

        
        //if (Keyboard.current.vKey.wasPressedThisFrame)
        //{
        //    menuMouseMode = true;
        //    mouseControls.MouseOnScreen = true;
        //    victoryScreen.SetActive(true);
        //    Debug.Log("Screen activation works", this);
        //}
        //if (Keyboard.current.bKey.wasPressedThisFrame)
        //{
        //    defeatScreen.SetActive(true);
        //}

    }
    //public void ActivateVictory()
    //{
    //    menuMouseMode = true;
    //    mouseControls.MouseOnScreen = true;
    //    victoryScreen.SetActive(true);
    //}

    //public void ActivateDefeat()
    //{
    //    menuMouseMode = true;
    //    mouseControls.MouseOnScreen = true;
    //    defeatScreen.SetActive(true);
    //}

    public void ReloadCurrentScene()
    {
        // Reloads the active scene using its build index
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        menuMouseMode = false;
    }

    public void QuitGame()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    public void showCredits()
    {
        creditScreen.SetActive(true);
    }

    public void changeMenuPage(string wantedPage)
    {
        foreach (var key in MenuPages.Keys)
        {
            if (key == wantedPage)
            {
                if (wantedPage == "Game")
                {
                    menuMouseMode = false;
                    mouseControls.MouseOnScreen = false;
                    mouseControls.LockedRotation = false;
                    playerMovement.LockedMvt = false;
                }
                else
                {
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
                MenuPages.TryGetValue(key, out GameObject notPage);
                notPage.SetActive(false);
            }
        }
    }
}
