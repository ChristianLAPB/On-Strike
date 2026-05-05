using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class GameTimer : MonoBehaviour
{
    public float timeRemaining = 600f;
    public TMP_Text timerText;
    public GameObject gameoverMenu;

    private bool timerIsRunning = true;
    public GameObject firstSelectedButton;
    private bool gameOverShown = false;
    public TMP_Text deliveriesText;
    public deliverySystem deliverySystem;
    public playerMovement player;

    // Update is called once per frame
    void Update()
    {
        if (timerIsRunning)
        {
            timeRemaining -= Time.deltaTime;
            DisplayTime(timeRemaining);
        }
        if (!gameOverShown && timeRemaining <= 0f)
        {
            //times up
            timeRemaining = 0f;
            timerIsRunning = false;
            gameOverShown = true;
            GameOver();
        }


    }

    void DisplayTime(float timeToDisplay)
    {
        timeToDisplay += 1;
        float minutes = Mathf.FloorToInt(timeToDisplay / 60);
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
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
        yield return null;

        EventSystem.current.SetSelectedGameObject(firstSelectedButton);
    }


}