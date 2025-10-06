using UnityEngine;

public class leftRollerSkating :MonoBehaviour
{
    public GameObject turningLeft;

    public playerMovement playerMSound;

    void Start()
    {
        turningLeft.SetActive(false);
    }

    void Update()
    {
        if (playerMSound.inMotionSound == true)
        {
            if (playerMSound.onGround == true)
            {
                if (playerMSound.turningLeft == true)
                {
                    turningLeft.SetActive(true);
                }
                else
                {
                    turningLeft.SetActive(false);
                }
            }
            else
            {
                turningLeft.SetActive(false);
            }
        }
        else
        {
            turningLeft.SetActive(false);
        }
    }
}
