using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public float timeRemaining = 600f;
    public TMP_Text timerText;
    public GameObject gameoverMenu;

    private bool timerIsRunning = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    
    }

    // Update is called once per frame
    void Update()
    {
        if (timerIsRunning)
        {
            timeRemaining -= Time.deltaTime;
            DisplayTime(timeRemaining);
        }
        if (timeRemaining <= 0f)
        {
            //times up
            timeRemaining = 0f;
            timerIsRunning = false;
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
        Time.timeScale = 1f;

        gameoverMenu.SetActive(true);
    }


}