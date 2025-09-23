using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;
using static UnityEngine.GraphicsBuffer;
//using Input = UnityEngine.Input;
using Unity.VisualScripting;

public class playerMovement : MonoBehaviour
{

    public Rigidbody rb;
    public float moveSpeed;  
    public float rotationSpeed = 200f;
    public Vector3 moveDir;

    public GameObject player;
    public GameObject rolling;

    private Vector2 leftJoyStick;
    private Vector2 rightJoyStick;

    Vector2 averageM;
    Vector3 moving;
    float vel;

    public float acceleration = 10f;
    public float maxSpeed = 20f;
    public float turningSpeed = 90f;
    public float drag = 1f;
    //public InputActionReference move;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("start");
      
        rolling.SetActive(false);
        //Debug.Log("Active map: " + GetComponent<PlayerInput>().currentActionMap.name);
        
    }

    // Update is called once per frame
    void Update()
    {
        float playerY = transform.localEulerAngles.y;

        averageM = (leftJoyStick + rightJoyStick) / 2f;
        moving = new Vector3(averageM.x,0,averageM.y);
        vel = moving.magnitude;

        if (leftJoyStick.y > 0.1 && rightJoyStick.y > 0.1) {
            rolling.SetActive(true);
            Debug.Log("FORWARDS");
            player.transform.Translate(moving.normalized * moveSpeed * Time.deltaTime * vel);
           // rb.AddForce(transform.forward * averageM * acceleration,ForceMode.Acceleration);

            //RIGHT
           if (leftJoyStick.x > 0.2 && rightJoyStick.x > 0.2)
            {
                Vector3 rotation = new Vector3(0, averageM.x * (rotationSpeed/2) * Time.deltaTime * vel, 0);
                player.transform.Rotate(rotation);
            }
            //LEFT
            if (leftJoyStick.x < -0.2 && rightJoyStick.x < -0.2)
            {
                Vector3 rotation = new Vector3(0, averageM.x * (rotationSpeed/2) * Time.deltaTime * vel, 0);
                player.transform.Rotate(rotation);
            }
        }
        else {
            rolling.SetActive(false);
        }
        if (leftJoyStick.y < -0.5 && rightJoyStick.y < -0.5)
        {
            Debug.Log("BACKWARDS");
            player.transform.Translate(Vector3.back * moveSpeed * Time.deltaTime * vel);

        }
        else
        {
            rolling.SetActive(false);
        }

        //TURN LEFT
        if (leftJoyStick.x < -0.2 && rightJoyStick.x < -0.2)
        {
            Debug.Log("LEFT");
            Vector3 rotation = new Vector3(0, averageM.x * rotationSpeed * Time.deltaTime * vel, 0);
            player.transform.Rotate(rotation);
            
        }
        //TURN RIGHT
        if (leftJoyStick.x > 0.2 && rightJoyStick.x > 0.2)
        {
            Debug.Log("RIGHT");
            Vector3 rotation = new Vector3(0, averageM.x * rotationSpeed * Time.deltaTime * vel, 0);
            player.transform.Rotate(rotation);

        }


        rb.linearVelocity *= (1f - drag * Time.fixedDeltaTime);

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
