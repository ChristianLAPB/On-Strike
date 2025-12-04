using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseMenu;               
    public GameObject firstSelectedButton;
    public GameObject pauseButtonUI;


    private bool isPaused = false;

    void Update()
    {
        //press x or a to pause
        if (UnityEngine.InputSystem.Gamepad.current?.buttonSouth.wasPressedThisFrame == true)
        {
            TogglePause();
        }

        //keyboard test
        if (UnityEngine.InputSystem.Keyboard.current?.escapeKey.wasPressedThisFrame == true)
        {
            TogglePause();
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
        pauseButtonUI.SetActive(false);
        EventSystem.current.SetSelectedGameObject(firstSelectedButton); 
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;                        
        pauseMenu.SetActive(false);
        pauseButtonUI.SetActive(true);
        EventSystem.current.SetSelectedGameObject(null);
    }

    /*
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);     
    }*/
}
