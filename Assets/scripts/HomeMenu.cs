using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class HomeMenu : MonoBehaviour
{
    void OnEnable()
    {
        var ui = InputSystem.actions.FindActionMap("UI", true);
        ui.Enable();
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(2);
    }

    public void HowToPlay()
    {
        SceneManager.LoadScene(4);
    }
}

