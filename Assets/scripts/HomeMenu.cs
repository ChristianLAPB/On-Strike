using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class HomeMenu : MonoBehaviour
{
    public GameObject firstSelectedButton;
    void OnEnable()
    {
        var ui = InputSystem.actions.FindActionMap("UI", true);
        ui.Enable();

        EventSystem.current.SetSelectedGameObject(firstSelectedButton);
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

