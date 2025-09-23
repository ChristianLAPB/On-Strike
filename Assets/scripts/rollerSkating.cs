using UnityEngine;
using UnityEngine.InputSystem;

public class rollerSKating : MonoBehaviour
{
    public GameObject rolling;

    private Vector2 leftJoyStick;
    private Vector2 rightJoyStick;

    void Start()
    {
        rolling.SetActive(false);
    }

    void Update()
    {
        if (leftJoyStick.y > 0.1 && rightJoyStick.y > 0.1)
        {
            rolling.SetActive(true);
            Debug.Log("Started");
        }
        else if (leftJoyStick.y < -0.5 && rightJoyStick.y < -0.5)
        {
            rolling.SetActive(true);
            Debug.Log("Started");
        }
        else
        {
            rolling.SetActive(false);
            Debug.Log("Stopped");
        }
    }
    public void OnLeftJoyStick(InputAction.CallbackContext context)
    {
        leftJoyStick = context.ReadValue<Vector2>();
        Debug.Log("LEFT");
    }
    public void OnRightJoyStick(InputAction.CallbackContext context)
    {
        rightJoyStick = context.ReadValue<Vector2>();
        Debug.Log("RIGHT");
    }
}

