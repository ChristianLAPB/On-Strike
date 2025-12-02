using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using UnityEngine.SceneManagement;


public class skipButton : MonoBehaviour
{
    public GameObject button;
    public float delay = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (button != null)
        {
            button.SetActive(false);
            StartCoroutine(showButton());
        }
    }

    IEnumerator showButton()
    {
        yield return new WaitForSeconds(delay);

        button.SetActive(true);
        EventSystem.current.SetSelectedGameObject(button);
     
    }

    public void LoadScene()
    {
        SceneManager.LoadScene(3);
    }
}
