using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverMenu : MonoBehaviour
{
    public TMP_Text deliveriesText;
    public GameObject firstSelectedButton;

    void OnEnable()
    {
        deliveriesText.text = "Deliveries Completed: " + deliverySystem.finalDeliveriesCompleted;

        EventSystem.current.SetSelectedGameObject(firstSelectedButton);
    }

    public void RestartGame()
    {
        
        SceneManager.LoadScene(3);
    }

    public void Home()
    {
       
        SceneManager.LoadScene(0);
    }
}
