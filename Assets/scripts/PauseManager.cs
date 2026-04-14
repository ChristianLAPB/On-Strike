using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject controlsMenu;
    public GameObject gameoverMenu;
    public GameObject firstSelectedButton;
    public GameObject pauseButtonUI;
    public GameObject pauseFirstButton;
    public GameObject controlsBackButton;

    public deliverySystem deliverySystem;

    private bool isPaused = false;

    void OnEnable()
    {
        var ui = InputSystem.actions.FindActionMap("UI", true);
        ui.Enable();

        EventSystem.current.SetSelectedGameObject(firstSelectedButton);
    }
    void Start()
    {
        // Enable UI input when scene loads
        var ui = InputSystem.actions.FindActionMap("UI", true);
        ui.Enable();

        // Select first button
        EventSystem.current.SetSelectedGameObject(firstSelectedButton);
    }

    void Update()
    {
        if (Gamepad.current?.buttonWest.wasPressedThisFrame == true)
        {
            TogglePause();
        }

        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
        {
            TogglePause();
        }
        if (deliverySystem.deliveriesCompleted == 14)
        {
            Time.timeScale = 1f;

            gameoverMenu.SetActive(true);
        }
    }

    public void TogglePause()
    {
        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;

        pauseMenu.SetActive(true);

        if (pauseButtonUI != null)
            pauseButtonUI.SetActive(false);

        EventSystem.current.SetSelectedGameObject(firstSelectedButton);
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;

        pauseMenu.SetActive(false);
        controlsMenu.SetActive(false);

        if (pauseButtonUI != null)
            pauseButtonUI.SetActive(true);

        EventSystem.current.SetSelectedGameObject(null);
    }

    public void OpenControlsMenu()
    {
        pauseMenu.SetActive(false);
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
        pauseMenu.SetActive(true);

        StartCoroutine(SelectPauseButton());
    }

    IEnumerator SelectPauseButton()
    {
        yield return null;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(pauseFirstButton);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(2);
    }
    public void Home()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(0);
    }
}