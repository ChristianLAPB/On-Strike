using UnityEngine;
using UnityEngine.InputSystem;

public class rollerSKating : MonoBehaviour
{
    public GameObject rolling;

    //private Vector2 leftJoyStick;
    //private Vector2 rightJoyStick;
    public playerMovement playerMSound;

    void Start()
    {
        rolling.SetActive(false);
    }

    void Update()
    {
        if (playerMSound.inMotionSound == true)
        {
            if (playerMSound.onGround == true)
            {
                if (playerMSound.turnDirection == 0)
                {
                    if (playerMSound.turningRight == true || playerMSound.turningLeft == true)
                    {
                        rolling.SetActive(false);
                        //Debug.Log("Stopped Roller Skates");
                    }
                    else
                    {
                        rolling.SetActive(true);
                        //Debug.Log("Started Roller Skates");
                    }
                }
                else
                {
                    rolling.SetActive(false);
                    //Debug.Log("Hard Turning");
                }
            }
            else
            {
                rolling.SetActive(false);
                //Debug.Log("Stopped Roller Skates");
            }
        }
        else
        {
            rolling.SetActive(false);
       //     Debug.Log("Stopped Roller Skates");
        }
        /*if (leftJoyStick.y > 0.1 && rightJoyStick.y > 0.1)
        {
            rolling.SetActive(true);
            Debug.Log("Started Roller Skates");
        }
        else if (leftJoyStick.y < -0.5 && rightJoyStick.y < -0.5)
        {
            rolling.SetActive(true);
            Debug.Log("Started Roller Skates");
        }
        else if (leftJoyStick.x > 0.2 && rightJoyStick.x > 0.2)
        {
            rolling.SetActive(true);
            Debug.Log("Started Roller Skates");
        }
        else if (leftJoyStick.x < -0.2 && rightJoyStick.x < -0.2)
        {
            rolling.SetActive(true);
            Debug.Log("Started Roller Skates");
        }
        else
        {
            rolling.SetActive(false);
            Debug.Log("Stopped Roller Skates");
        }
    }
    public void OnLeftJoyStick(InputAction.CallbackContext context)
    {
        leftJoyStick = context.ReadValue<Vector2>();
        Debug.Log("LEFT SKATE");
    }
    public void OnRightJoyStick(InputAction.CallbackContext context)
    {
        rightJoyStick = context.ReadValue<Vector2>();
        Debug.Log("RIGHT SKATE");
    }*/
    }
}

