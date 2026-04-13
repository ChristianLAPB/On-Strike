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
        //    Debug.Log("In Motion");
            if (playerMSound.onGround == true)
            {
       //         Debug.Log("On Ground");
                if (playerMSound.turnDirection == 1)
                {
                    turningRight.SetActive(true);
          //          Debug.Log("Right Audio On");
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
