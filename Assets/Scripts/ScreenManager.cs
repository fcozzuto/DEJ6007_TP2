using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ScreenManager : MonoBehaviour
{
    public GameObject victoryScreen;
    public GameObject defeatScreen;
    public GameObject creditScreen;
    public GameObject cameraRig;
    private BasicCameraOrbit mouseControls;
    private bool MenuMouseMode;
    private void Start()
    {
        mouseControls = cameraRig.GetComponent<BasicCameraOrbit>();
        mouseControls.MouseOnScreen = false;
        MenuMouseMode = false;
    }

    void Update()
    {
        if (!MenuMouseMode && Mouse.current.leftButton.wasPressedThisFrame)
        {
            mouseControls.MouseOnScreen = false;
        }
        
        if (Keyboard.current.vKey.wasPressedThisFrame)
        {
            MenuMouseMode = true;
            mouseControls.MouseOnScreen = true;
            victoryScreen.SetActive(true);
            Debug.Log("Screen activation works", this);
        }
        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            defeatScreen.SetActive(true);
        }

    }
    public void ActivateVictory()
    {
        MenuMouseMode = true;
        mouseControls.MouseOnScreen = true;
        victoryScreen.SetActive(true);
    }

    public void ActivateDefeat()
    {
        MenuMouseMode = true;
        mouseControls.MouseOnScreen = true;
        defeatScreen.SetActive(true);
    }

    public void ReloadCurrentScene()
    {
        // Reloads the active scene using its build index
        Debug.Log("Supposed to reload", this);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        MenuMouseMode = false;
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
}
