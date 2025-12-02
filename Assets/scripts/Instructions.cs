using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Instructions : MonoBehaviour
{
    public GameObject backButton;

    void OnEnable()
    {
        var ui = InputSystem.actions.FindActionMap("UI", true);
        ui.Enable();

        EventSystem.current.SetSelectedGameObject(backButton);
    }

    public void Back()
    {
        SceneManager.LoadScene(0);
    }
}
