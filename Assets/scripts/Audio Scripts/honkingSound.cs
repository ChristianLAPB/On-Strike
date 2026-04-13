using UnityEngine;
using UnityEngine.InputSystem;

public class honking : MonoBehaviour
{
    public GameObject honk;

    //private Vector2 leftJoyStick;
    //private Vector2 rightJoyStick;
    public playerMovement playerMSound;
   

    void Start()
    {
        honk.SetActive(false);
    }

    void Update()
    {
        if (playerMSound.inMotionSound == true)
        {
            honk.SetActive(true);

           // Debug.Log("Started Honk");
        }
        else
        {
            honk.SetActive(false);
           // Debug.Log("Stopped Honk");
        }

        /*if (leftJoyStick.y > 0.1 && rightJoyStick.y > 0.1)
        {
            honk.SetActive(true);
            Debug.Log("Started Honk");
        }
        else if (leftJoyStick.y < -0.5 && rightJoyStick.y < -0.5)
        {
            honk.SetActive(true);
            Debug.Log("Started Honk");
        }
        else if (leftJoyStick.x > 0.2 && rightJoyStick.x > 0.2)
        {
            honk.SetActive(true);
            Debug.Log("Started Honk");
        }
        else if (leftJoyStick.x < -0.2 && rightJoyStick.x < -0.2)
        {
            honk.SetActive(true);
            Debug.Log("Started Honk");
        }
        else
        {
            honk.SetActive(false);
            Debug.Log("Stopped Honk");
        }
    }
    public void OnLeftJoyStick(InputAction.CallbackContext context)
    {
        leftJoyStick = context.ReadValue<Vector2>();
        Debug.Log("LEFT HONK");
    }
    public void OnRightJoyStick(InputAction.CallbackContext context)
    {
        rightJoyStick = context.ReadValue<Vector2>();
        Debug.Log("RIGHT HONK");
    }*/
    }
}
