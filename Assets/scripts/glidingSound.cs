using UnityEngine;

public class glidingSound : MonoBehaviour 
{
    public GameObject glidingSoundOn;

    public playerMovement playerMSound;

    void Start()
    {
        glidingSoundOn.SetActive(false);
    }

    void Update()
    {
        if (playerMSound.isGliding == true)
        {
            glidingSoundOn.SetActive(true);
        }
        else
        {
            glidingSoundOn.SetActive(false);
        }
    }
}
