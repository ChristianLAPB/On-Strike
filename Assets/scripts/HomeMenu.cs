using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;


public class HomeMenu : MonoBehaviour
{
    public GameObject controlsMenu;
    public GameObject homescreenMenu;
    public GameObject pauseFirstButton;
    public GameObject controlsBackButton;

    public void ShowControlsMenu()
    {
        controlsMenu.SetActive(true);
    }

    void OnEnable()
    {
        var ui = InputSystem.actions.FindActionMap("UI", true);
        ui.Enable();
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }

    public void OpenControlsMenu()
    {
        homescreenMenu.SetActive(false);
        controlsMenu.SetActive(true);

        StartCoroutine(SelectControlsButton());
    }

    IEnumerator SelectControlsButton()
    {
        yield return null;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(controlsBackButton);
    }

    public void HowToPlayDisable()
    {
        controlsMenu.SetActive(false);
        homescreenMenu.SetActive(true);

        StartCoroutine(SelectPauseButton());
    }

    IEnumerator SelectPauseButton()
    {
        yield return null;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(pauseFirstButton);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;

        #if UNITY_WEBGL
                Debug.Log("Quit not supported in WebGL");
        #endif
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
                Application.Quit();
        #endif
    }
}


