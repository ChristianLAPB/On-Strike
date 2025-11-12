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

    private dialogueManager manager;
    private GameObject player;

    void Start()
    {
        manager = FindFirstObjectByType<dialogueManager>();
        player = GameObject.FindGameObjectWithTag("Player");
    }

    public bool playerInRange = false;
    private bool hasTalked = false;
    private bool hasPackage = false;
    private bool hasPackageTalked = false;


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

        Dialogue dialogueOption = null;
        if (hasPackage && !hasPackageTalked && deliveryDialogue != null) //Delivery talk
        {
            dialogueOption = deliveryDialogue;
            hasPackageTalked = true; //Will only play once when the player initally brings package
        }
        else if (hasPackage && hasPackageTalked && afterDeliveryDialogue != null) //After delivery talk
        {
            dialogueOption = afterDeliveryDialogue;
        }
        else if (!hasTalked && dialogue != null)// First talk
        {
            dialogueOption = dialogue;
            hasTalked = true;
        }
        else if (afterFirstDialogue != null)
        {
            dialogueOption = afterFirstDialogue;
        }

        manager.StartDialogue(dialogueOption);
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
