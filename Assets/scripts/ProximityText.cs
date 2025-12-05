using UnityEngine;
using TMPro;

public class ProximityText : MonoBehaviour
{
    public Canvas worldCanvas;
    public TMP_Text promptText;
    public string message = "Press X or A to interact";

    public bool faceCamera = true;

    void Start()
    {
        worldCanvas.gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            promptText.text = message;
            worldCanvas.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            worldCanvas.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (faceCamera && worldCanvas.gameObject.activeSelf)
        {
            worldCanvas.transform.LookAt(Camera.main.transform);
            worldCanvas.transform.Rotate(0, 180, 0); 
        }
    }
}
