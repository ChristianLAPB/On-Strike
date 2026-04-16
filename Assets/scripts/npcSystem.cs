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
    public playerMovement player2;
    public questEntry deliveryToGive;
    //public questEntry expectedDelivery;

    public bool giveDeliveryOnFirstTalk = true;

    void Start()
    {
        player2 = FindFirstObjectByType<playerMovement>();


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
        if (!playerInRange)
            return;

        //Debug.Log("interact with npc");

        if (manager.dialogeActive)
        {
            manager.DisplayNextSentence();
            return;
        }

        TriggerDialogue();
    }


    public void TriggerDialogue()
    {
        //FindFirstObjectByType<dialogueManager>().StartDialogue(dialogue);
        //manager.StartDialogue(dialogue);
        //Debug.Log("DeliveryComplete?: " + deliveryCompleted);

        //Debug.Log("NPC " + NPCID +" | hasTalked=" + hasTalked +" | deliveryCompleted=" + deliveryCompleted +" | hasPackageTalked=" + hasPackageTalked);

        //Debug.Log("StartDialogue called with: " + dialogue.name);
        //Debug.Log("Sentence count: " + dialogue.sentences.Length);

        Dialogue dialogueOption = null;
        if (deliveryCompleted && !hasPackageTalked && deliveryDialogue != null) //Delivery talk
        {
            //Debug.Log("TEXTAFTERDEL");
            dialogueOption = deliveryDialogue;
            manager.StartDialogue(dialogueOption);
            hasPackageTalked = true; //Will only play once when the player initally brings package
            compass.RemoveDeliveryMarker(birdMarker);
            if (NPCID == 1)
            {
                player2.SendLCDMessage("She's kinda lazy");
            }
            if (NPCID == 2)
            {
                deliveryManager.StartStaggeredDeliveries();
            }
            if (NPCID == 7)
            {
                player2.SendLCDMessage("Does she like me");
            }
            if (NPCID == 4)
            {
                player2.SendLCDMessage("He scares me");
            }
            if (NPCID == 5)
            {
                player2.SendLCDMessage("whats with him");
            }

        }
        else if (deliveryCompleted && hasPackageTalked && afterDeliveryDialogue != null) //After delivery talk
        {
            //Debug.Log("TEXTAFTERDEL__2");
            dialogueOption = afterDeliveryDialogue;
            manager.StartDialogue(dialogueOption);
            if (NPCID == 1)
            {
                player2.SendLCDMessage("She's kinda lazy");
            }
            if (NPCID == 1)
            {
                player2.SendLCDMessage("Check the phone");
            }
        }
        else if (!hasTalked && dialogue != null)// First talk
        {
            //Debug.Log("FIRST DIALOGUE");

            hasTalked = true;

            dialogueOption = dialogue;

            manager.StartDialogue(dialogueOption);

            if (giveDeliveryOnFirstTalk && deliveryToGive != null)
            {
                TryGiveDelivery(dialogue);
            }

            // Start dialogue AFTER giving delivery

            if (NPCID == 1)
            {
                player2.SendLCDMessage("I love my mom!!");
            }

            if (NPCID == 7)
            {
                player2.SendLCDMessage("Damn she baddie");
            }
            if (NPCID == 2)
            {
                player2.SendLCDMessage("oh... you");
            }
            //Give the quest if there is one
            return;
        }
        else if (afterFirstDialogue != null)
        {
            //Debug.Log("AFTER FIRST DIALOGUE");
            dialogueOption = afterFirstDialogue;
            manager.StartDialogue(dialogueOption);
            if (NPCID == 2)
            {
                player2.SendLCDMessage("do it yourself");
            }
        }

        if (dialogueOption == null)
        {
            //Debug.LogError("DialogueOption is NULL on NPC " + NPCID);
            return;
        }
        //Debug.Log("Dialogue name: " + dialogueOption.name);
        //Debug.Log("Sentence count actual: " + dialogueOption.sentences.Length);
        //manager.StartDialogue(dialogueOption);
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
        //Debug.Log("SHOWBIRDICON_2 on NPC " + NPCID);

        if (compass == null)
            compass = FindFirstObjectByType<compass>();

        if (compass == null)
        {
            //Debug.LogError("Compass NULL");
            return;
        }

        if (birdMarker != null)
        {
            compass.AddDeliveryMarker(birdMarker);
        }

        if (packageMarker != null)
        {
            compass.RemoveDeliveryMarker(packageMarker);
        }
    }


}
