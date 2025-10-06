using UnityEngine;

public class rightRollerSkating : MonoBehaviour
{
    public GameObject turningRight;

    public playerMovement playerMSound;

    void Start()
    {
        turningRight.SetActive(false);
    }

    void Update()
    {
        if (playerMSound.inMotionSound == true)
        {
            if (playerMSound.onGround == true)
            {
                if (playerMSound.turningRight == true)
                {
                    turningRight.SetActive(true);
                }
                else
                {
                    turningRight.SetActive(false);
                }
            }
            else
            {
                turningRight.SetActive(false);
            }
        }
        else
        {
            turningRight.SetActive(false);
        }
    }
}
