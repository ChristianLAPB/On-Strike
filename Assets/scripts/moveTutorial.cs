using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Windows;


public class moveTutorial : MonoBehaviour
{

    public TMP_Text dialogueText;
    public float typeSpeed = 0.05f;
    public Transform player;

    public playerMovement playerMovement_;


    private enum Step { Forward, Backward, Turn, Pivot, Strafe, Jump, Glide, Done }
    private Step currentStep = Step.Forward;

    private Vector3 stepForwardDir;
    private Vector3 stepStartPos;


    public float requiredForwardDistance = 10f;
    public float requiredBackwardDistance = 10f;

    public void ShowText(string message)
    {
        StopAllCoroutines(); // stop previous typing
        StartCoroutine(TypeText(message));
    }

    private IEnumerator TypeText(string message)
    {
        dialogueText.text = "";
        foreach (char c in message)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }
    }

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
                    Debug.Log("Backward done! Tutorial step complete!");
                    stepStartPos = player.position;
                    stepForwardDir = player.forward;
                }
                break;
            case Step.Turn:
                if (backwardsMoved >= requiredForwardDistance)
                {
                    currentStep = Step.Pivot;
                    Debug.Log("Backward done! Tutorial step complete!");
                }
                break;
            case Step.Pivot:
                if (backwardsMoved >= requiredForwardDistance)
                {
                    currentStep = Step.Done;
                    Debug.Log("Backward done! Tutorial step complete!");
                }
                break;
        }
        
    }
}
