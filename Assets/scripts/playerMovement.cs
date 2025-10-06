//using Input = UnityEngine.Input;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.Windows;
using static UnityEngine.GraphicsBuffer;

public class playerMovement : MonoBehaviour
{

    public Rigidbody rb;
    public float moveSpeed;  
    public float rotationSpeed = 200f;
    public Vector3 moveDir;

    public GameObject player;

    AudioManager audioManager;

    private Vector2 leftJoyStick;
    private Vector2 rightJoyStick;

    Vector2 averageM;
    Vector3 moving;
    float vel;

    public float acceleration = 10f;
    public float maxSpeed = 20f;
    public float turningSpeed = 90f;
    public float drag = 1f;

    //jump vars
    public float jumpForce = 7f;
    public int maxJumps = 2;
    private int jumpCount = 0;
    public bool onGround = true;
    bool isStill;
    public Animator animator;
    bool isSteering = false;
    //public InputActionReference move;
    float angle;
    Vector3 move_;


    public bool inMotionSound = false;
    public bool turningRight = false;
    public bool turningLeft = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("start");

        //Debug.Log("Active map: " + GetComponent<PlayerInput>().currentActionMap.name);
        animator.SetInteger("moveInt", 1);
    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit hit;
        float playerY = transform.localEulerAngles.y;

        averageM = (leftJoyStick + rightJoyStick) / 2f;
        moving = new Vector3(averageM.x,0,averageM.y);
        vel = moving.magnitude;

        if (leftJoyStick.y > 0.1 && rightJoyStick.y > 0.1) {
            //audioManager.PlaySFX(audioManager.rolling);
            Debug.Log("FORWARDS");
            //player.transform.Translate(moving.normalized * moveSpeed * Time.deltaTime * vel); Can't use transform as it screws with rigidbody - MP
            move_ = moving.normalized * moveSpeed * vel;

            if (Physics.SphereCast(transform.position, 0.6f, move_.normalized, out hit, 1f))
            {
                angle = Vector3.Angle(hit.normal, Vector3.up);
                if(angle > 90f && onGround)
                {
                    move_ = Vector3.ProjectOnPlane(move_, hit.normal);
                }
                   
            }
            //rb.MovePosition(rb.position + transform.TransformDirection(move_));
            Vector3 moveWorld = transform.TransformDirection(move_);
            rb.linearVelocity = new Vector3(moveWorld.x, rb.linearVelocity.y, moveWorld.z);

            //RIGHT
            if (leftJoyStick.x > 0.2 && rightJoyStick.x > 0.2 && leftJoyStick.y > 0.5 && rightJoyStick.y > 0.5)
            {
                Vector3 rotation = new Vector3(0, averageM.x * (rotationSpeed/2) * Time.deltaTime * vel, 0);
                player.transform.Rotate(rotation);
                isSteering = true;
                animator.SetInteger("moveInt", 3);
            }
            //LEFT
            else if (leftJoyStick.x < -0.2 && rightJoyStick.x < -0.2 && leftJoyStick.y > 0.5 && rightJoyStick.y > 0.5)

            {
                Vector3 rotation = new Vector3(0, averageM.x * (rotationSpeed/2) * Time.deltaTime * vel, 0);
                player.transform.Rotate(rotation);
                animator.SetInteger("moveInt", 4);
                isSteering = true;
            }
            else
            {
                animator.SetInteger("moveInt", 2);
                isSteering = false;
            }
        }
        else
        {
          
            isSteering = false;
        }
        if (leftJoyStick.y < -0.5 && rightJoyStick.y < -0.5 )
        {
            Debug.Log("BACKWARDS");
            //player.transform.Translate(Vector3.back * moveSpeed * Time.deltaTime * vel);
            //rb.MovePosition(rb.position - transform.forward * moveSpeed * vel * Time.deltaTime);
            rb.linearVelocity = new Vector3(-transform.forward.x * moveSpeed * vel, rb.linearVelocity.y, -transform.forward.z * moveSpeed * vel);
            animator.SetInteger("moveInt", 7);

        }

        //TURN LEFT
        if (leftJoyStick.x < -0.2 && rightJoyStick.x < -0.2 && isSteering == false)
        {
           Debug.Log("TURN LEFT");
            Vector3 rotation = new Vector3(0, averageM.x * rotationSpeed * Time.deltaTime * vel, 0);
            player.transform.Rotate(rotation);
            animator.SetInteger("moveInt", 5);
            turningLeft = true;

        }
        else
        {
            turningLeft = false;
        }
        //TURN RIGHT
        if (leftJoyStick.x > 0.2 && rightJoyStick.x > 0.2 && isSteering == false)
        {
            //Debug.Log("TURN RIGHT");
            Vector3 rotation = new Vector3(0, averageM.x * rotationSpeed * Time.deltaTime * vel, 0);
            player.transform.Rotate(rotation);
            animator.SetInteger("moveInt", 6);
            turningRight = true;

        }
        else
        {
            turningRight = false;
        }


            rb.linearVelocity *= (1f - drag * Time.fixedDeltaTime);

        if (leftJoyStick.x < 0.2 && rightJoyStick.x < 0.2 && leftJoyStick.x > -0.2 && rightJoyStick.x > -0.2 && leftJoyStick.y < 0.2 && rightJoyStick.y < 0.2 && leftJoyStick.y > -0.2 && rightJoyStick.y > -0.2) // Must be a better way to do this - MP
        {
            animator.SetBool("boolIdle", true);
            animator.SetInteger("moveInt", 1);
            inMotionSound = false;
        }
        else
        {
            animator.SetBool("boolIdle", false);
            //its moving 
            inMotionSound = true;
        }
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Armature|inAir") && onGround == false)
        {
            if(animator.GetInteger("jumpInt") != 1)
            {
                animator.SetInteger("jumpInt", 3);
            }
            
            Debug.Log("AIR");
        }
    }

    public void OnLeftJoyStick(InputAction.CallbackContext context)
    {
        leftJoyStick = context.ReadValue<Vector2>();
        Debug.Log("LEFT");
        //turningLeft = true;
    }
    public void OnRightJoyStick(InputAction.CallbackContext context)
    {
        rightJoyStick = context.ReadValue<Vector2>();
        Debug.Log("RIGHT");
        //turningRight = true;
    }

    //jump stuff
    public void OnJump(InputAction.CallbackContext context)
    {
  

        if (context.performed)
        {

                if (jumpCount < maxJumps)
                {
                    Jump();
                }
                else
                {
                    Debug.Log("jump blocked max jumps reached.");
                }
          
        }
    }

    void Jump()
    {
        animator.SetFloat("speed", 2f);
        if (rb == null)
        {
            Debug.LogWarning("Jump called but rb is null!");
            return;
        }

        // reset vertical velocity for consistent jump height
        Vector3 v = rb.linearVelocity;
        v.y = 0f;
        rb.linearVelocity = v;
        if (onGround == true)
        {
            animator.SetInteger("jumpInt", 1);
        }
        else
        {
            animator.SetInteger("jumpInt", 2);
        }
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        jumpCount++;
        onGround = false;
        Debug.Log("Jump executed. jumpCount = " + jumpCount);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onGround = true;
            jumpCount = 0;
            animator.SetInteger("jumpInt", 4);
            Debug.Log("on ground now");
        }
   
    }
    /* MOVE INT
     * 1 = jump ground 
     * 2 = jump air
     * 3 = in air
     * 4 = landing
     * 5 = into glide
     * 6 = out of glide
     * 7 = gliding
    */

}
