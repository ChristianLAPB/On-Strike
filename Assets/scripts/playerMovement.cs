//using Input = UnityEngine.Input;
using NUnit.Framework.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO.Ports;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.Windows;
using static UnityEngine.GraphicsBuffer;

public class playerMovement : MonoBehaviour
{

    public Rigidbody rb;
    public float moveSpeed;
    public float rotationSpeed = 150f;
    public Vector3 moveDir;

    public GameObject player;

    public deliverySystem deliverySystem;
    AudioManager audioManager;

    private Vector2 leftJoyStick;
    private Vector2 rightJoyStick;

    Vector2 averageM;
    Vector3 moving;
    float vel;
    public float turningSpeedSolo = 3f;
    public float turnAcceleration = 45f;
    public float acceleration = 10f;
    public float deceleration = 5f;
    public float maxSpeed = 20f;
    public float turningSpeed = 55f;
    public float drag = 1f;

    public float stopTurnSpeed = 10f;

    //jump vars
    public float jumpForce = 65f;
    public int maxJumps = 2;
    private int jumpCount = 0;
    public bool onGround = true;

    //glide vars
    public float fallMultiplier = 2f;
    public float glideForce = 30f;
    public float glideCooldown = 0.5f;
    public float glideDuration = 0.3f;

    private bool isGlideButtonHeld = false;

    private bool canGlide = true;
    public bool isGliding = false;
    private float glideTimer = 0f;

    private bool dashActive = false;
    private float dashTimer = 0f;
    public float dashDuration = 0.1f; // very short dash

    public GameObject honk;

    public bool DL1 = true; //enable forwards
    public bool DL2 = true; //enable backwards
    public bool DL3 = true; // enable turning - two sticks
    public bool DL4 = true; // enable pivot
    public bool DL5 = true; // enable strafe 
    public bool DL6 = true; // enable jump
    public bool DL7 = true; // enable glide

    private float upHeldTime = 0f;
    private float strafeHeldTime = 0f;
    private float stopHeldTime = 0f;

    public float requiredUpTime = 5f;
    public float requiredStrafeTime = 2f;
    public float requiredStopTime = 2f;

    public bool tutorialUpCheck = false;
    public bool tutorialStrafeCheck = false;
    public bool tutorialStopCheck = false;

    public bool timeCheckUp = false;
    public bool timeCheckStrafe = false;
    public bool timeCheckStop = false;

    bool isStill;
    public Animator animator;
    bool isSteering = false;
    //public InputActionReference move;
    float angle;
    Vector3 move_;

    public bool freezeMoves = false;

    private static PlayerControl playerControl;
    public dialogueManager dialogueManager;


    private void Awake()
    {
        if (playerControl == null)
            playerControl = new PlayerControl();
    }
    private void OnEnable()
    {
        playerControl.movement.Jump.performed -= OnJump;
        playerControl.movement.Jump.performed += OnJump;

        playerControl.movement.LeftJoyStick.performed -= OnLeftJoyStick;
        playerControl.movement.LeftJoyStick.performed += OnLeftJoyStick;

        playerControl.movement.LeftJoyStick.canceled -= OnLeftJoyStick;
        playerControl.movement.LeftJoyStick.canceled += OnLeftJoyStick;

        playerControl.movement.RightJoyStick.performed -= OnRightJoyStick;
        playerControl.movement.RightJoyStick.performed += OnRightJoyStick;

        playerControl.movement.RightJoyStick.canceled -= OnRightJoyStick;
        playerControl.movement.RightJoyStick.canceled += OnRightJoyStick;

        playerControl.movement.Glide.performed -= OnGlide;
        playerControl.movement.Glide.performed += OnGlide;

        playerControl.movement.Glide.canceled -= OnGlide;
        playerControl.movement.Glide.canceled += OnGlide;

        playerControl.movement.Phone.performed -= OnPhone;
        playerControl.movement.Phone.performed += OnPhone;

        playerControl.movement.Interact.performed -= OnInteraction;
        playerControl.movement.Interact.performed += OnInteraction;

        playerControl.Enable();
    }
    private void OnDisable()
    {
        playerControl.movement.LeftJoyStick.performed -= OnLeftJoyStick;
        playerControl.movement.LeftJoyStick.canceled -= OnLeftJoyStick;

        playerControl.movement.RightJoyStick.performed -= OnRightJoyStick;
        playerControl.movement.RightJoyStick.canceled -= OnRightJoyStick;

        playerControl.movement.Jump.performed -= OnJump;

        playerControl.movement.Glide.performed -= OnGlide;
        playerControl.movement.Glide.canceled -= OnGlide;

        playerControl.movement.Interact.performed -= OnInteraction;

        playerControl.movement.Phone.performed -= OnPhone;

        playerControl.Disable();
    }

    SerialPort port = new SerialPort("COM3", 9600);

    public AudioClip honkClip;

    public AudioSource audioSource;

    public bool inMotionSound = false;
    public bool turningRight = false;
    public bool turningLeft = false;
    public bool pickUpPackage = false;
    void Start()
    {
        port.ReadTimeout = 15;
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
        

        if (dialogueManager.dialogeActive)
        {
            // Stop all movement
            rb.linearVelocity = Vector3.zero;

            return;
        }

        //Movement stuff all moved to fixed updated to keep everything standardized 



        if (port.IsOpen)
        {
            try
            {
                string message = port.ReadLine().Trim();
                // Expecting something like "1,0" or "0,1"
                string[] parts = message.Split(',');

                if (parts.Length == 2)
                {
                    bool buttonPressed = parts[0] == "1";
                    bool hallActive = parts[1] == "1";

                    // --- Button pressed ---
                    if (buttonPressed)
                    {
                        //honk.SetActive(true);
                        audioSource.PlayOneShot(honkClip);
                        SendLCDMessage("honkk!");
                        Debug.Log("Button pressed!");
                    }

                    // --- Hall sensor triggered ---
                    if (hallActive)
                    {
                        Debug.Log("Magnet detected!");
                        SendLCDMessage("I love smoking!!!!");
                        moveSpeed = 30f;
                        // Do whatever you want in Unity here!
                    }
                    
                }

                //string message = port.ReadLine();
                //if (message.Trim() == "H")
                //{
                //    honk.SetActive(true);
                //    SendLCDMessage("honkk!");
                //    
                //}
            }
            catch (System.TimeoutException)
            {
                //
            }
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
    bool isGrounded;
    public LayerMask groundMask;
    public LayerMask wallMask;
    void checkOnGround()
    {
        isGrounded = Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, 0.5f , groundMask);
    }

    private float LSMagnitude;
    private float RSMagnitude;
    private float normalizedMagnitude;
    private float LSAngle;
    private float RSAngle;
    private float speed;
    private float wallCooldown = 0f;
    private const float wallStickTime = 0.15f; // seconds to keep sliding

    public float turnDirection = 0;

    void FixedUpdate()
    {
        if (dialogueManager.dialogeActive)
        {
            // Stop all movement
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            return;
        }


        if (!DL3)
        {
            rb.angularVelocity = Vector3.zero;
            moveDir.x = 0f;

        }
        // The strength of the joystick movement
        LSMagnitude = leftJoyStick.magnitude;
        RSMagnitude = rightJoyStick.magnitude;



        //Get the angle for movement option limits
        LSAngle = Mathf.Atan2(leftJoyStick.x, leftJoyStick.y) * Mathf.Rad2Deg;
        RSAngle = Mathf.Atan2(rightJoyStick.x, rightJoyStick.y) * Mathf.Rad2Deg;

        normalizedMagnitude = (LSMagnitude + RSMagnitude) / 2f;

        if (LSAngle < 0) LSAngle += 360f;
        if (RSAngle < 0) RSAngle += 360f;

        Vector2 angleNorm = (leftJoyStick + rightJoyStick) / 2f;
        if (angleNorm.magnitude > 1f)
            angleNorm.Normalize();

        

        bool bothSticksActive = (LSMagnitude > 0.1f && RSMagnitude > 0.1f);
        bool LStickActive = (LSMagnitude > 0.1f && RSMagnitude < 0.1f);
        bool RStickActive = (LSMagnitude < 0.1f && RSMagnitude > 0.1f);

        float angleRad_L = LSAngle * Mathf.Deg2Rad;
        float angleRad_R = RSAngle * Mathf.Deg2Rad;

        float forwardAmount_L = Mathf.Cos(angleRad_L); // 1 = forward, 0 = sideways, -1 = backwards
        float forwardAmount_R = Mathf.Cos(angleRad_R);
        float turnAmount_L = Mathf.Sin(angleRad_L);  // 1 = right, -1 = left
        float turnAmount_R = Mathf.Sin(angleRad_R);
        float turnAmountNorm = (turnAmount_L + turnAmount_R) / 2f; ;
        float forwardAmountNorm = (forwardAmount_L + forwardAmount_R) / 2f;



        bool isStopping = false;

        Vector3 localMove = new Vector3(angleNorm.x, 0f, angleNorm.y);
        // Vector3 MoveDirection = transform.TransformDirection(localMove);

        Vector3 moveInput_L = new Vector3(leftJoyStick.x, 0f, leftJoyStick.y).normalized;
        Vector3 moveInput_R = new Vector3(rightJoyStick.x, 0f, rightJoyStick.y).normalized;
        Vector3 moveInput_N = new Vector3(angleNorm.x, 0f, angleNorm.y).normalized;


        float angle_N = Mathf.Atan2(angleNorm.x, angleNorm.y) * Mathf.Rad2Deg;
        Vector3 MoveDirection = Quaternion.Euler(0, angle_N, 0) * Vector3.forward;

        bool hitWallThisFrame = false;
        bool isAgainstWall = false;
        checkOnGround();
      //  Debug.Log("On Ground: " + isGrounded);

        
        Vector3 inputWorld = transform.rotation * moveInput_N;

        if (bothSticksActive)
        {
            if (( ((LSAngle < 315 && LSAngle > 225) && (RSAngle > 45 && RSAngle < 135)) || ((LSAngle < 135 && LSAngle > 45) && (RSAngle > 225 && RSAngle < 315)) ) && isGrounded) //Stop movement  <-- --> || --> <--
            {
                Debug.Log("STOPPPPP");
                rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, Vector3.zero, 25f * Time.fixedDeltaTime);
                rb.angularVelocity = Vector3.Lerp(rb.angularVelocity, Vector3.zero, 25f * Time.fixedDeltaTime);
                isStopping = true;
                animator.SetInteger("moveInt", 7);
                if (timeCheckStop == true)
                {
                    stopHeldTime += Time.fixedDeltaTime;
                    if (stopHeldTime >= requiredStopTime && !tutorialStopCheck)
                    {
                        tutorialStopCheck = true;
                        timeCheckStop = false;
                    }
                }

            }
            else if ((LSAngle < 135 || LSAngle > 225) && (RSAngle < 135 || RSAngle > 225))
            {
                if (!DL1) return;
                isStopping = false;
                bool slidingMode = wallCooldown > 0f;

                //float targetSpeed = maxSpeed * normalizedMagnitude * Mathf.Max(0f, forwardAmountNorm);
                //Vector3 targetVel = transform.rotation * moveInput_N.normalized * maxSpeed * normalizedMagnitude;
                Vector3 targetVel = transform.rotation * moveInput_N * moveSpeed; //change movespeed to targetSpeed so it moves in place
                Vector3 targetVel2 = targetVel;

                if(!DL3)
                    targetVel = transform.forward * moveInput_N.z * moveSpeed;
                //rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, targetVel, acceleration * Time.fixedDeltaTime);




                if (Physics.Raycast(transform.position, targetVel2.normalized, out RaycastHit hit, 1.2f))
                {
                    if (hit.collider.CompareTag("Wall"))
                    {
                        hitWallThisFrame = true;
                        Debug.Log("collide");
                        targetVel2 = Vector3.ProjectOnPlane(targetVel, hit.normal);
                    }
                }

                if (hitWallThisFrame)
                    wallCooldown = wallStickTime; // refresh stickiness
                else
                    wallCooldown -= Time.fixedDeltaTime;

                float damping = slidingMode ? 0.2f : acceleration * Time.fixedDeltaTime;
                Vector3 horizontalVel = Vector3.Lerp(
                    new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z),
                    targetVel,
                    damping
                );
                rb.linearVelocity = new Vector3(horizontalVel.x, rb.linearVelocity.y, horizontalVel.z);




                //TURNING
                if(DL3)
                {
                    
                    if (!slidingMode)
                    {
                        float turnStrength = turnAmountNorm * normalizedMagnitude * Mathf.Deg2Rad;
                        Vector3 turnAmount = new Vector3(0f, turnStrength * turningSpeed, 0f);
                        rb.angularVelocity = Vector3.Lerp(rb.angularVelocity, turnAmount, turnAcceleration * Time.fixedDeltaTime);
                    }
                    else
                    {
                        Vector3 flatVel = new Vector3(rb.angularVelocity.x, 0f, rb.angularVelocity.z);
                        if (flatVel.sqrMagnitude > 0.01f)
                        {
                            Quaternion targetRot = Quaternion.LookRotation(flatVel);
                            rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, targetRot, 180f * Time.fixedDeltaTime));
                        }

                        rb.angularVelocity = Vector3.zero;
                    }
                }
                else
                {
                    rb.angularVelocity = Vector3.zero;
                    rb.MoveRotation(rb.rotation);

                }

            }

            //Backwards
            if ((LSAngle < 225 && LSAngle > 135) && (RSAngle < 225 && RSAngle > 135) && DL2)
            {
                if (timeCheckStop == true)
                {
                    stopHeldTime += Time.fixedDeltaTime;
                    if (stopHeldTime >= requiredStopTime && !tutorialStopCheck)
                    {
                        tutorialStopCheck = true;
                        timeCheckStop = false;
                    }
                }
                isStopping = false;
                speed = moveSpeed * normalizedMagnitude;
                //transform.position += transform.forward * speed * Time.deltaTime;
                Vector3 targetVel = -transform.forward * speed;
                // Debug.Log("BACKWARDS");
                //  rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, targetVel, acceleration * Time.fixedDeltaTime);
                rb.linearVelocity = targetVel;
                animator.SetInteger("moveInt", 7);
            }



        }
        else if (LStickActive)
        {
            isStopping = false;
            
            if ((LSAngle > 315 || LSAngle < 45) && DL4)
            {
                float turnStrength = 0;// = turnAmount_L * LSMagnitude * Mathf.Deg2Rad;

                if (leftJoyStick.y > 0.1f)
                {
                    turnStrength = -1f;
                    if(timeCheckUp == true)
                    {
                        upHeldTime += Time.fixedDeltaTime;
                        if (upHeldTime >= requiredUpTime && !tutorialUpCheck)
                        {
                            tutorialUpCheck = true;
                            timeCheckUp = false;
                        }
                    }
                    
                }

                Vector3 targetVel = transform.rotation * moveInput_N;


                Vector3 turnAmount = new Vector3(0f, turnStrength * turningSpeedSolo, 0f);
                rb.angularVelocity = Vector3.Lerp(rb.angularVelocity, turnAmount, 1f * Time.fixedDeltaTime);

            }
            else if ((LSAngle > 225 && LSAngle < 315) && DL5)
            {
                if (timeCheckStrafe == true)
                {
                    strafeHeldTime += Time.fixedDeltaTime;
                    if (strafeHeldTime >= requiredStrafeTime && !tutorialStrafeCheck)
                    {
                        tutorialStrafeCheck = true;
                        timeCheckStrafe = false;
                    }
                }

                Vector3 moveDir = -transform.right;// * leftJoyStick.x;
                Vector3 targetVel = moveDir * moveSpeed;
                rb.linearVelocity = Vector3.Lerp(rb.linearVelocity,new Vector3(targetVel.x, rb.linearVelocity.y, targetVel.z),acceleration * Time.fixedDeltaTime);
                rb.angularVelocity = Vector3.Lerp(rb.angularVelocity, Vector3.zero, stopTurnSpeed * Time.fixedDeltaTime);
            }
        }
        else if (RStickActive)
        {
            isStopping = false;
            if ((RSAngle > 315 || RSAngle < 45) && DL4)
            {
                float turnStrength = 0;// = turnAmount_L * LSMagnitude * Mathf.Deg2Rad;

                if (rightJoyStick.y > 0.1f)
                {
                    turnStrength = 1f;
                    if (timeCheckUp == true)
                    {
                        upHeldTime += Time.fixedDeltaTime;
                        if (upHeldTime >= requiredUpTime && !tutorialUpCheck)
                        {
                            tutorialUpCheck = true;
                            timeCheckUp = false;
                        }
                    }
                   
                }

                Vector3 targetVel = transform.rotation * moveInput_N;


                Vector3 turnAmount = new Vector3(0f, turnStrength * turningSpeedSolo, 0f);
                rb.angularVelocity = Vector3.Lerp(rb.angularVelocity, turnAmount, 1f * Time.fixedDeltaTime);

            }
            else if ((RSAngle > 45 && RSAngle < 135) && DL5)
            {
                if (timeCheckStrafe == true)
                {
                    strafeHeldTime += Time.fixedDeltaTime;
                    if (strafeHeldTime >= requiredStrafeTime && !tutorialStrafeCheck)
                    {
                        tutorialStrafeCheck = true;
                        timeCheckStrafe = false;
                    }
                }

                Vector3 moveDir = transform.right;// * leftJoyStick.x;
                Vector3 targetVel = moveDir * moveSpeed;
                rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, new Vector3(targetVel.x, rb.linearVelocity.y, targetVel.z), acceleration * Time.fixedDeltaTime);
                rb.angularVelocity = Vector3.Lerp(rb.angularVelocity, Vector3.zero, stopTurnSpeed * Time.fixedDeltaTime);
            }
        }
        else
            MoveDirection = Vector3.zero;


        if (normalizedMagnitude < 0.1f)
        {
            rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, Vector3.zero, deceleration * Time.fixedDeltaTime);
            rb.angularVelocity = Vector3.Lerp(rb.angularVelocity, Vector3.zero, stopTurnSpeed * Time.fixedDeltaTime);


        }

        if ((!isGrounded || !onGround ) && rb.linearVelocity.y < 0)
        {
            rb.AddForce(Vector3.up * Physics.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime, ForceMode.VelocityChange);
        }

        //side angles
        // Vector3 target = transform.right * (intensity * sideSpeed);
        //rb.velocity = Vector3.Lerp(rb.velocity, target, acceleration * Time.deltaTime);


        if (freezeMoves)//disables movement for things like talking to npcs 
        {
           // rb.linearVelocity = Vector3.zero;

        }

        

        if (!isGliding)
        {

         //   rb.linearVelocity *= (1f - drag * Time.fixedDeltaTime);
        }

        //fixing gravity for jump 
        if ((!isGrounded || !onGround) && rb.linearVelocity.y < 0)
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
            if(isStopping == false)
            {
                if (turnAmountNorm > 0.6f)
                {
                    animator.SetInteger("moveInt", 6);        // Hard right
                    turnDirection = 1;
                }
                else if (turnAmountNorm > 0.2f)
                {
                    animator.SetInteger("moveInt", 3);        // Light right
                    turnDirection = 0;
                }
                else if (turnAmountNorm < -0.6f)
                {
                    animator.SetInteger("moveInt", 5);       // Hard left
                    turnDirection = -1;
                }
                else if (turnAmountNorm < -0.2f)
                {
                    animator.SetInteger("moveInt", 4);       //light  left
                    turnDirection = 0;
                }
                else
                {
                    animator.SetInteger("moveInt", 2);
                    turnDirection = 0;
                }
            }
            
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

        
    }


    private float lastJumpTime = 0f;
    private float jumpCooldown = 0.15f;

    //jump stuff
    public void OnJump(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        if (Time.time - lastJumpTime < jumpCooldown)
            return;

        lastJumpTime = Time.time;

        if (DL6 && jumpCount < maxJumps)
        {
            Jump();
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

        Vector3 horizontal = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        if (horizontal.magnitude < 1f) 
        {
            float forwardBoost = 5f;   
            rb.AddForce(transform.forward * forwardBoost, ForceMode.Impulse);
        }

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
        if(DL7)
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



    private List<packageData> carriedPackages = new List<packageData>();
    public List<questEntry> currentPackageDeliveries = new List<questEntry>();


    public void OnInteraction(InputAction.CallbackContext context)
    {

        //attempt to deliver a package - it will see if this is the right package in the function
        if (nearbyNPC != null && nearbyNPC.IsPlayerInRange())
        {
          
            bool delivered = DeliverPackageToNPC(nearbyNPC);
            if (delivered) return;
        }

        //talk to NPC
        if (nearbyNPC != null && nearbyNPC.IsPlayerInRange())
        {
            nearbyNPC.Interact();
        }

        //Pick up a package
        if (packageN != null)
        {
            Debug.Log("PICKUP1");
            PickUpPackage(packageN);
            return;
        }


    }

    private bool DeliverPackageToNPC(npcSystem npc)
    {
        if (carriedPackages.Count == 0) return false;

        for (int i = 0; i < currentPackageDeliveries.Count; i++)
        {
            if (currentPackageDeliveries[i].deliveryGiverID == npc.NPCID)
            {
                var deliveryManager = FindFirstObjectByType<deliverySystem>();
                deliveryManager.MarkObjectiveCompleted(currentPackageDeliveries[i]);

                carriedPackages.RemoveAt(i);
                currentPackageDeliveries.RemoveAt(i);

                npc.hasPackage = false;
                npc.hasPackageTalked = false;
                npc.deliveryCompleted = true;
                npc.TriggerDialogue();

                Debug.Log($"Delivered package to NPC {npc.NPCID}");
                return true;
            }
        }

        Debug.Log("No matching package for this NPC");
        return false;
    }

    public questEntry currentPackageDelivery;

    private void PickUpPackage(package pkg)
    {
        pickUpPackage = true;
        //packageData = pkg.data;
        //currentPackageDelivery = pkg.sourceDelivery;
        carriedPackages.Add(pkg.data);
        currentPackageDeliveries.Add(pkg.sourceDelivery);

        Destroy(pkg.gameObject);

        var deliveryManager = FindFirstObjectByType<deliverySystem>();
       
        deliveryManager.MarkObjectivePickedUp(pkg.sourceDelivery);

        /*
        if (currentPackageDelivery.deliveryGiver != null)
        {
            Debug.Log("SHOWBIRDICON_000");
            npcSystem giver = currentPackageDelivery.deliveryGiver.GetComponent<npcSystem>();
            if (giver != null)
            {
                Debug.Log("SHOWBIRDICON_111");
                giver.OnCorrectPackagePickedUp();
                giver.ReceivePackage();
            }
        }*/

        npcSystem[] npcs = FindObjectsByType<npcSystem>(
        FindObjectsInactive.Include,
        FindObjectsSortMode.None
        );

        foreach (var npc in npcs)
        {
            //if (npc.deliveryToGive == currentPackageDelivery)
            if (npc.deliveryToGive == pkg.sourceDelivery)
            {
                npc.ReceivePackage();           
                npc.OnCorrectPackagePickedUp();   
                break; // stop after first match onnly one
            }
        }
        compass compassInstance = FindFirstObjectByType<compass>();
        if (pkg.sourceDelivery.runtimeMarker != null)
        {
            compassInstance.RemoveDeliveryMarker(pkg.sourceDelivery.runtimeMarker);
            pkg.sourceDelivery.runtimeMarker = null;
        }

        if (pkg.deliveryNPC != null)
        {
            Debug.Log("SHOWBIRDICON_2");
            pkg.deliveryNPC.OnCorrectPackagePickedUp();
        }
        

        packageN = null;
        Debug.Log($"Picked up package: {packageData.packageName}");
        Debug.Log("PICKUP");
    }

    
    /*
    private void DeliverPackage()
    {
        Debug.Log($"Delivered package: {packageData.packageName} to NPC!");
        if (nearbyNPC != null)
        {
            nearbyNPC.ReceivePackage(); 
            nearbyNPC.TriggerDialogue(); 
        }

        packageData = null; //wipes inventory - will change after tutorial so he can have a carrying capacity
    }*/


    public bool DeliverPackage()
    {
        if (currentPackageDelivery == null) return false;


        //THIS is if the package is NOT the right one!!!
        if (nearbyNPC == null || nearbyNPC.NPCID != currentPackageDelivery.deliveryGiverID)
        {
            Debug.Log("This NPC is NOT the delivery target!!!");
            return false;
        }


        Debug.Log($"Delivered package: {packageData.packageName} to NPC!");

        // Complete the delivery objective
        var deliveryManager = FindFirstObjectByType<deliverySystem>();
        deliveryManager.MarkObjectiveCompleted(currentPackageDelivery);

        packageData = null;
        currentPackageDelivery = null;

        nearbyNPC.hasPackage = false;
        nearbyNPC.hasPackageTalked = false;
        nearbyNPC.deliveryCompleted = true;
        pickUpPackage = false;

        nearbyNPC.TriggerDialogue();

        return true;
    }


    public void OnPhone(InputAction.CallbackContext context)
    {
        if (deliverySystem.phoneOpen == false)
            deliverySystem.phoneOpen = true;
        else
            deliverySystem.phoneOpen = false;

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
