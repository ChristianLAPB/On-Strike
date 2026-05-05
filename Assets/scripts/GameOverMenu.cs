using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameOverMenu : MonoBehaviour
{
    public TMP_Text deliveriesText;
    public GameObject firstSelectedButton;
    public deliverySystem deliverySystem;
    public GameObject gameoverMenu;
    public playerMovement player;

    private bool gameOverShown = false;

    void Update()
    {
        if (!gameOverShown && deliverySystem.deliveriesCompleted == 14)
        {
            gameOverShown = true;
            GameOver();
        }
    }

    void GameOver()
    {
        Time.timeScale = 0f;

        player.enabled = false;   //stop player input

        deliveriesText.text = "Deliveries Completed: " + deliverySystem.deliveriesCompleted + "/14";

        gameoverMenu.SetActive(true);
        EventSystem.current.sendNavigationEvents = true;

        StartCoroutine(SelectButton());
    }

    IEnumerator SelectButton()
    {
        yield return null; // better than WaitForSecondsRealtime here

        EventSystem.current.SetSelectedGameObject(firstSelectedButton);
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
