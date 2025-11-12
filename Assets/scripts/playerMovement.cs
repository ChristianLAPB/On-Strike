//using Input = UnityEngine.Input;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.Windows;
using static UnityEngine.GraphicsBuffer;
using System.IO.Ports;
using System.Collections;
using System.Collections.Generic;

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

    //glide vars
    public float fallMultiplier = 7f;         
    public float glideForce = 30f;           
    public float glideCooldown = 0.5f;
    public float glideDuration = 0.3f;

    private bool isGlideButtonHeld = false;

    private bool canGlide = true;
    private bool isGliding = false;
    private float glideTimer = 0f; 

    private bool dashActive = false;
    private float dashTimer = 0f;
    public float dashDuration = 0.1f; // very short dash

    public GameObject honk;

    bool isStill;
    public Animator animator;
    bool isSteering = false;
    //public InputActionReference move;
    float angle;
    Vector3 move_;

    public bool freezeMoves = false;

    private PlayerControl playerControl;

    private void Awake()
    {
        playerControl = new PlayerControl();
    }
    private void OnEnable()
    {
        playerControl.movement.Interact.performed += OnInteraction;
        playerControl.Enable();
    }
    private void OnDisable()
    {
        playerControl.movement.Interact.performed -= OnInteraction;
        playerControl.Disable();
    }

    SerialPort port = new SerialPort("COM3", 9600);



    public bool inMotionSound = false;
    public bool turningRight = false;
    public bool turningLeft = false;
  
    void Start()
    {
        port.ReadTimeout = 25;
        try
        {
            port.Open();
            System.Threading.Thread.Sleep(2000);
            Debug.Log("Arduino connected!");
        }
        catch
        {
            Debug.LogError("Can't open serial port!");
        }

        //    Debug.Log("start");

        //Debug.Log("Active map: " + GetComponent<PlayerInput>().currentActionMap.name);
        animator.SetInteger("moveInt", 1);
    }

    public void SendLCDMessage(string message, float duration = 3f)
    {
        if (port.IsOpen)
        {
            port.WriteLine(message); 
            StartCoroutine(ClearMessageAfter(duration));
        }
    }
        private IEnumerator ClearMessageAfter(float duration)
        {
        yield return new WaitForSeconds(duration);
        if (port.IsOpen)
            port.WriteLine(" ");
        }
    void OnApplicationQuit()
    {
        if (port.IsOpen)
            port.Close();
    }

   

    // Update is called once per frame
    void Update()
    {
       

       //Movement stuff all moved to fixed updated to keep everything standardized 

        
       
        if (port.IsOpen)
        {
            try
            {
                string message = port.ReadLine();
                if (message.Trim() == "HONK")
                {
                    honk.SetActive(true);
                    SendLCDMessage("honkk!");
                }
            }
            catch (System.TimeoutException)
            {
                //
            }
        }
    }

    void FixedUpdate()
    {

        if(freezeMoves)//disables movement for things like talking to npcs 
        {
            rb.linearVelocity = Vector3.zero;

        }

        Vector3 moveWorld = transform.TransformDirection(moving.normalized * moveSpeed * vel);

        RaycastHit hit;
        float playerY = transform.localEulerAngles.y;
        bool bothSticksActive = (leftJoyStick.magnitude > 0.1f && rightJoyStick.magnitude > 0.1f);

        averageM = (leftJoyStick + rightJoyStick) / 2f;
        moving = new Vector3(averageM.x, 0, averageM.y);
        vel = moving.magnitude;

        //new
        // float turningIntensity = Mathf.Abs((leftJoyStick.x + rightJoyStick.x) / 2f);
        // float turnSlowdown = Mathf.Lerp(1f, 0.4f, turningIntensity);
        float forwardAmount = Mathf.Abs(averageM.y);
        float turnAmount = Mathf.Abs(averageM.x);

        float moveScale = Mathf.Clamp01(forwardAmount - (turnAmount * 0.1f));
        moveScale = Mathf.Lerp(0.2f, 1f, moveScale);
        // moveSpeed *= moveScale;

        float turnScale = Mathf.Lerp(1f, 2.5f, turnAmount);

        float scaledMoveSpeed = moveSpeed * moveScale;

        if (bothSticksActive && leftJoyStick.y > 0.1 && rightJoyStick.y > 0.1)
        {
            //audioManager.PlaySFX(audioManager.rolling);
            //  Debug.Log("FORWARDS");
            //player.transform.Translate(moving.normalized * moveSpeed * Time.deltaTime * vel); Can't use transform as it screws with rigidbody - MP
            move_ = moving.normalized * scaledMoveSpeed * vel;
            // if turning horizontally without forward input, reduce forward movement heavily
            if (Mathf.Abs(averageM.x) > 0.4f && Mathf.Abs(averageM.y) < 0.3f)
            {
                move_ *= 0.1f; 
            }
            if (Physics.SphereCast(transform.position, 0.6f, move_.normalized, out hit, 1f))
            {
                angle = Vector3.Angle(hit.normal, Vector3.up);
                if (angle > 90f && onGround)
                {
                    move_ = Vector3.ProjectOnPlane(move_, hit.normal);
                }

            }
            //rb.MovePosition(rb.position + transform.TransformDirection(move_));
            moveWorld = transform.TransformDirection(move_);
            if (!dashActive)
            {
                rb.linearVelocity = new Vector3(moveWorld.x, rb.linearVelocity.y, moveWorld.z);
            }
            else
            {
                dashTimer -= Time.deltaTime;
                if (dashTimer <= 0f)
                {
                    dashActive = false;
                }
            }

            //RIGHT
            if (bothSticksActive && leftJoyStick.x > 0.2 && rightJoyStick.x > 0.2 && leftJoyStick.y > 0.5 && rightJoyStick.y > 0.5)
            {
                Vector3 rotation = new Vector3(0, averageM.x * (rotationSpeed * turnScale) * Time.deltaTime * vel, 0);
                player.transform.Rotate(rotation);
                isSteering = true;
                animator.SetInteger("moveInt", 3);
            }
            //LEFT
            else if (bothSticksActive && leftJoyStick.x < -0.2 && rightJoyStick.x < -0.2 && leftJoyStick.y > 0.5 && rightJoyStick.y > 0.5)

            {
                Vector3 rotation = new Vector3(0, averageM.x * (rotationSpeed * turnScale) * Time.deltaTime * vel, 0);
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
        if (bothSticksActive && leftJoyStick.y < -0.5 && rightJoyStick.y < -0.5)
        {
            //     Debug.Log("BACKWARDS");
            //player.transform.Translate(Vector3.back * moveSpeed * Time.deltaTime * vel);
            //rb.MovePosition(rb.position - transform.forward * moveSpeed * vel * Time.deltaTime);
            rb.linearVelocity = new Vector3(-transform.forward.x * moveSpeed * vel, rb.linearVelocity.y, -transform.forward.z * moveSpeed * vel);
            animator.SetInteger("moveInt", 7);

        }

        //TURN LEFT
        if (leftJoyStick.x < -0.2 && rightJoyStick.x < -0.2 && isSteering == false)
        {
            //   Debug.Log("TURN LEFT");
            Vector3 rotation = new Vector3(0, averageM.x * rotationSpeed * turnScale * Time.deltaTime * vel, 0);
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
            Vector3 rotation = new Vector3(0, averageM.x * rotationSpeed * turnScale * Time.deltaTime * vel, 0);
            player.transform.Rotate(rotation);
            animator.SetInteger("moveInt", 6);
            turningRight = true;

        }
        else
        {
            turningRight = false;
        }


        if (!isGliding)
        {

            rb.linearVelocity *= (1f - drag * Time.fixedDeltaTime);
        }

        //fixing gravity for jump 
        if (!onGround && rb.linearVelocity.y < 0)
        {
            rb.AddForce(Vector3.up * Physics.gravity.y * (fallMultiplier - 1) * Time.deltaTime, ForceMode.VelocityChange);
        }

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
            if (animator.GetInteger("jumpInt") != 1)
            {
                animator.SetInteger("jumpInt", 3);
            }

            Debug.Log("AIR");
        }



        if (isGlideButtonHeld && (!onGround || moving.magnitude > 0.1f))
        {
            if (!isGliding)
            {
                Debug.Log("Glide started!");
                isGliding = true;
            }

            //this mixes forward direction with current velocity for smoother turning
            Vector3 glideDir = transform.forward; // always go in facing direction
            float currentY = rb.linearVelocity.y;       // keep vertical velocity
            Vector3 glideVelocity = glideDir * glideForce;
            glideVelocity.y = currentY;

            rb.linearVelocity = glideVelocity; // apply glide velocity
            return; // skip normal movement while gliding
        }
        else
        {
            isGliding = false; //stop glide if button not held or player stops moving
        }

        rb.linearVelocity = new Vector3(moveWorld.x, rb.linearVelocity.y, moveWorld.z);

        
        if (!dashActive)
            rb.linearVelocity *= (1f - drag * Time.fixedDeltaTime);

        if (!onGround && rb.linearVelocity.y < 0)
        {
            rb.AddForce(Vector3.up * Physics.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime, ForceMode.VelocityChange);
        }
    }


    public void OnLeftJoyStick(InputAction.CallbackContext context)
    {
        leftJoyStick = context.ReadValue<Vector2>();
    //    Debug.Log("LEFT");
        //turningLeft = true;
    }
    public void OnRightJoyStick(InputAction.CallbackContext context)
    {
        rightJoyStick = context.ReadValue<Vector2>();
      //  Debug.Log("RIGHT");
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
              //      Debug.Log("jump blocked max jumps reached.");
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
       // Debug.Log("Jump executed. jumpCount = " + jumpCount);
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

    //gliding stuffs
    public void OnGlide(InputAction.CallbackContext context)
    {
        if (context.performed && !isGliding)
        {
            //start glide
            isGlideButtonHeld = true;
            Debug.Log("Glide started!");
            SendLCDMessage("I'm FLYING!");
        }
        else if (context.canceled)
        {
            //stop glide immediately when releasing trigger
            isGlideButtonHeld = false;
            isGliding = false;
            Debug.Log("Glide ended!");
        }
    }
    private npcSystem nearbyNPC;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<npcSystem>(out var npc))
        {
            nearbyNPC = npc;
        }
        if (other.TryGetComponent(out package pkg))
            packageN = pkg;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<npcSystem>(out var npc) && npc == nearbyNPC)
        {
            nearbyNPC = null;
        }
        if (other.TryGetComponent(out package pkg) && pkg == packageN)
            packageN = null;
    }

    private package packageN;
    private packageData packageData;


    public void OnInteraction(InputAction.CallbackContext context)
    {
        if (nearbyNPC != null && nearbyNPC.IsPlayerInRange())
        {
            nearbyNPC.Interact();
        }

        if (packageData != null && nearbyNPC != null && nearbyNPC.IsPlayerInRange())
        {
            DeliverPackage();
            return;
        }

        
        if (packageN != null && packageData == null)
        {
            Debug.Log("PICKUP1");
            PickUpPackage(packageN);
            return;
        }


    }
    private void PickUpPackage(package pkg)
    {
        packageData = pkg.data;
        Destroy(pkg.gameObject); 
        packageN = null;
        Debug.Log($"Picked up package: {packageData.packageName}");
        Debug.Log("PICKUP");
    }

    private void DeliverPackage()
    {
        Debug.Log($"Delivered package: {packageData.packageName} to NPC!");
        if (nearbyNPC != null)
        {
            nearbyNPC.ReceivePackage(); 
            nearbyNPC.TriggerDialogue(); 
        }

        packageData = null; //wipes inventory - will change after tutorial so he can have a carrying capacity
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
