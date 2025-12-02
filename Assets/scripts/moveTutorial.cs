using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.Windows;
using UnityEngine.EventSystems;

public class moveTutorial : MonoBehaviour
{

    public TMP_Text dialogueText;
    public TMP_Text dialogueText2;
    public float typeSpeed = 0.05f;
    public Transform player;

    public playerMovement playerMovement_;


    private enum Step { Forward, Backward, Turn, Stop, Pivot, Strafe, Jump, Glide, Done }
    private Step currentStep = Step.Forward;

    private Vector3 stepForwardDir;
    private Vector3 stepStartPos;

    public int turnRingNum = 0;
    public int jumpRingNum = 0;
    public int glideRingNum = 0;

    public bool turnYN = false;
    public bool glideYN = false;
    public bool jumpYN = false;

    bool firstTextDone = false;
    public float requiredForwardDistance = 10f;
    public float requiredBackwardDistance = 10f;


    public void ShowText(string message, System.Action OnFinish = null)
    {
        StopAllCoroutines(); // stop previous typing
        StartCoroutine(TypeText(message, OnFinish));
    }

    private IEnumerator TypeText(string message, System.Action OnFinish = null)
    {
        dialogueText.text = "";
        foreach (char c in message)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }
        firstTextDone = true;
        OnFinish?.Invoke();
    }

    public void ShowText2(string message)
    {
        StopAllCoroutines(); // stop previous typing
        StartCoroutine(TypeText2(message));
    }
    private IEnumerator TypeText2(string message)
    {
        dialogueText2.text = "";
        foreach (char c in message)
        {
            dialogueText2.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }
    }
    public GameObject ringTurn1;
    public GameObject ringTurn2;
    public GameObject ringTurn3;

    public GameObject ringJump1;
    public GameObject ringJump2;
    public GameObject ringJump3;

    public GameObject ringGlide1;
    public GameObject ringGlide2;
    public GameObject ringGlide3;

    public GameObject pillar1;
    public GameObject pillar2;
    public GameObject pillar3;

    private bool doneTextShown = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ShowText("Push both sticks up to move forwards");

        stepStartPos = player.transform.position;
        stepForwardDir = player.forward;


        playerMovement_.DL1 = true;
        playerMovement_.DL2 = false;
        playerMovement_.DL3 = false;
        playerMovement_.DL4 = false;
        playerMovement_.DL5 = false;
        playerMovement_.DL6 = false;
        playerMovement_.DL7 = false;

        ringTurn1.SetActive(false);
        ringTurn2.SetActive(false);
        ringTurn3.SetActive(false);

        ringJump1.SetActive(false);
        ringJump2.SetActive(false);
        ringJump3.SetActive(false);

        ringGlide1.SetActive(false);
        ringGlide2.SetActive(false);
        ringGlide3.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {


        Vector3 moveDelta = player.position - stepStartPos;
        float forwardMoved = Vector3.Dot(moveDelta, stepForwardDir);
        float backwardsMoved = Vector3.Dot(moveDelta, -stepForwardDir);


        switch (currentStep)
        {
            case Step.Forward:
                
                if (forwardMoved >= requiredForwardDistance)
                {
                    currentStep = Step.Backward;
                    ShowText("Push both back to go backwards");
                    stepStartPos = player.position;
                    stepForwardDir = player.forward;
                    playerMovement_.DL2 = true;
                }
                break;
            case Step.Backward:
                Debug.Log("BackUPPP");
                
                if (backwardsMoved >= requiredBackwardDistance)
                {
                    currentStep = Step.Turn;
                    ShowText("Push both sticks left or right to turn. Push Diagonally up for smaller turns! Try to pass through the 3 rings!", () => ShowText2("Try to pass through the 3 rings!"));
                    stepStartPos = player.position;
                    stepForwardDir = player.forward;
                    playerMovement_.DL3 = true;

                    ringTurn1.SetActive(true);
                    ringTurn2.SetActive(true);
                    ringTurn3.SetActive(true);
                    turnYN = true;
                }
                break;
            case Step.Turn:
                
                // if (firstTextDone == true);
                {
                   // ShowText2("Try to pass through the 3 rings!");
                    firstTextDone = false;
                }

                if (turnRingNum == 3)
                {
                    currentStep = Step.Stop;
                    turnYN = false;
                    ringTurn1.SetActive(false);
                    ringTurn2.SetActive(false);
                    ringTurn3.SetActive(false);
                    ShowText("Stop by pushing the two sticks together or away from each other");
                    playerMovement_.timeCheckStop = true;



                }
                break;
            case Step.Stop:
                if (playerMovement_.tutorialStopCheck == true)
                {
                    currentStep = Step.Pivot;
                    ShowText("Now Lets Pivot! Move only one stick forwards to pivot");
                    playerMovement_.DL4 = true;
                    playerMovement_.timeCheckUp = true;

                }
                break;
            case Step.Pivot:
                if (playerMovement_.tutorialUpCheck == true)
                {
                    currentStep = Step.Jump;
                    ShowText("Strafe by moving L stick left or R stick right");
                    playerMovement_.DL5 = true;
                    playerMovement_.timeCheckStrafe = true;

                }
                break;
            case Step.Jump:
                if (playerMovement_.tutorialStrafeCheck == true)
                {
                    currentStep = Step.Glide;
                    ShowText("Jump with L1. You can double jump!, Try to jump in the 3 rings!");
                    playerMovement_.DL6 = true;
                    ringJump1.SetActive(true);
                    ringJump2.SetActive(true);
                    ringJump3.SetActive(true);
                    jumpYN = true;
                }
                break;
            case Step.Glide:
                if (jumpRingNum == 3)//change
                {
                    currentStep = Step.Done;
                    ShowText("Glide while in the air with R1, Try for the ring in the center!");
                    playerMovement_.DL7 = true;
                    jumpYN = false;
                    ringJump1.SetActive(false);
                    ringJump2.SetActive(false);
                    ringJump3.SetActive(false);

                    ringGlide1.SetActive(true);
                    glideYN = true;
                }
                break;
            case Step.Done:
                if (glideRingNum == 1 && !doneTextShown)
                {
                    glideYN = false;
                    currentStep = Step.Done;
                    ringGlide1.SetActive(false);
                    ShowText("You are done! now WAKE UP!!!", () =>
                    {
                        // This runs after the text finishes
                        SceneManager.LoadScene("Tutorial"); // put your scene name here
                    });
                    //this only shows the "Y" idk why i assume it breaks before it ends?
                    doneTextShown = true;
                }
                break;
        }
        
    }
    /*
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("1223132Went through Ring!!");
        // Check if the entering object has a specific tag
        if (other.CompareTag("Player"))
        {
            Debug.Log("Went through Ring!!");
            turnRingNum += 1;
            other.gameObject.SetActive(false);
        }
    }
    */

 

}
