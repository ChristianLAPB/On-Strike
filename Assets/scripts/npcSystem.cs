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


    public bool playerInRange = false;
    private bool hasTalked = false;
    public bool hasPackage = false;
    public bool hasPackageTalked = false;

    public questEntry deliveryToGive;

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
            dialogueOption = deliveryDialogue;
            hasPackageTalked = true; //Will only play once when the player initally brings package

            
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
            TryGiveDelivery(dialogue); //Give the quest if there is one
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

 
    }



    public void ReceivePackage()
    {
        hasPackage = true;
        hasPackageTalked = false;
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


}
