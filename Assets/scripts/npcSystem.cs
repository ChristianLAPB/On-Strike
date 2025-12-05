using JetBrains.Annotations;
using NUnit.Framework.Internal.Commands;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
//sing UnityEngine.InputSystem;

public class npcSystem : MonoBehaviour
{
    public Dialogue dialogue;
    public Dialogue afterFirstDialogue;
    public Dialogue deliveryDialogue;
    public Dialogue afterDeliveryDialogue;

    public bool deliveryCompleted = false;
    private dialogueManager manager;
    private GameObject player;

    public int NPCID;

    public DeliveryMarker packageMarker;
    public DeliveryMarker birdMarker;

    compass compass;

    public bool playerInRange = false;
    private bool hasTalked = false;
    public bool hasPackage = false;
    public bool hasPackageTalked = false;

    private deliverySystem deliveryManager;

    public questEntry deliveryToGive;
    //public questEntry expectedDelivery;

    public bool giveDeliveryOnFirstTalk = true;

    void Start()
    {
        manager = FindFirstObjectByType<dialogueManager>();
        player = GameObject.FindGameObjectWithTag("Player");

        hasTalked = false;
        hasPackage = false;
        hasPackageTalked = false;
        deliveryCompleted = false;
        playerInRange = false;

        compass = FindFirstObjectByType<compass>();
        deliveryManager = FindFirstObjectByType<deliverySystem>();
    }



    public void Interact()
    {
        if (playerInRange)
        {
            Debug.Log("interact with npc");
            
           

            if (manager.dialogeActive)
            {
                manager.DisplayNextSentence();
            }
            else
            {
                TriggerDialogue();
            }

        }
    }


    public void TriggerDialogue()
    {
        //FindFirstObjectByType<dialogueManager>().StartDialogue(dialogue);
        //manager.StartDialogue(dialogue);
        Debug.Log("DeliveryComplete?: " + deliveryCompleted);

        Dialogue dialogueOption = null;
        if (deliveryCompleted && !hasPackageTalked && deliveryDialogue != null) //Delivery talk
        {
            Debug.Log("TEXTAFTERDEL");
            compass.RemoveDeliveryMarker(birdMarker);
            dialogueOption = deliveryDialogue;
            hasPackageTalked = true; //Will only play once when the player initally brings package
            if (NPCID == 2)
            {
                deliveryManager.StartStaggeredDeliveries();
            }

        }
        else if (deliveryCompleted && hasPackageTalked && afterDeliveryDialogue != null) //After delivery talk
        {
            Debug.Log("TEXTAFTERDEL__2");
            dialogueOption = afterDeliveryDialogue;
        }
        else if (!hasTalked && dialogue != null)// First talk
        {
            dialogueOption = dialogue;
            hasTalked = true;

            if (giveDeliveryOnFirstTalk && deliveryToGive != null)
            {
                TryGiveDelivery(dialogue);
            }
             //Give the quest if there is one
        }
        else if (afterFirstDialogue != null)
        {
            dialogueOption = afterFirstDialogue;
        }

        manager.StartDialogue(dialogueOption);
    }


    private void TryGiveDelivery(Dialogue dialogue)
    {
        if (dialogue.delivery == null) return;

        var deliveryManager = FindFirstObjectByType<deliverySystem>();

        deliveryManager.AddDelivery(dialogue.delivery);

        deliveryManager.SpawnPackageForDelivery(dialogue.delivery);

        if (packageMarker != null)
            compass.AddDeliveryMarker(packageMarker);

    }



    public void ReceivePackage()
    {
       // hasPackage = true;
        hasPackageTalked = false;
       // compass.RemoveDeliveryMarker(birdMarker);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }
    
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
    public bool IsPlayerInRange()
    {
        return playerInRange;
    }

    public void OnCorrectPackagePickedUp()
    {
        Debug.Log("SHOWBIRDICON_2");
        compass.AddDeliveryMarker(birdMarker);
        compass.RemoveDeliveryMarker(packageMarker);
    }
    

}
