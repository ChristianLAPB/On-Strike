using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using Unity.VisualScripting;
//using UnityEditor.Rendering;
using UnityEngine;


public class dialogueManager : MonoBehaviour
{
    public Queue<string> sentences;
    public bool dialogeActive = false;

    public TextMeshProUGUI textName;
    public TextMeshProUGUI textDialogue;

    public Animator animator;
    private playerMovement playerMovement;

    void Start()
    {
        sentences = new Queue<string>();
    }


    public void StartDialogue (Dialogue dialogue)
    {

        animator.SetBool("isOpen", true);

        playerMovement = FindFirstObjectByType<playerMovement>();
        if (playerMovement != null)
            playerMovement.freezeMoves = true;


        textName.text = dialogue.name;

        sentences.Clear();
;
        foreach (string sentence in dialogue.sentences)
        {
            sentences.Enqueue(sentence);
        }
        dialogeActive = true;
        DisplayNextSentence();

    }
    public void DisplayNextSentence()
    {
        if (sentences.Count == 0)
        {
            EndDialogue();
            return;
        }
        string sentence = sentences.Dequeue();
       // Debug.Log(sentence);
       //textDialogue.text = sentence;
       StopAllCoroutines();
       StartCoroutine(TypeSentence(sentence));
    }

    IEnumerator TypeSentence(string sentence)
    {
        textDialogue.text = "";
        foreach (char letter in sentence.ToCharArray())
        {
            textDialogue.text += letter;
            yield return null;
        }
    }
    void EndDialogue()
    {
        Debug.Log("End Convo");
        dialogeActive = false;
        animator.SetBool("isOpen", false);
        if (playerMovement != null)
            playerMovement.freezeMoves = false;

    }

}
