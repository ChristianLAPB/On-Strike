using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;

public class deliverySystem : MonoBehaviour
{

    public questEntry currentPackageDelivery;

    public GameObject phone;
    public bool phoneOpen = false;

    public Transform deliveryListContent;
    public GameObject deliveryEntrePrefab;
    public GameObject objectiveTextPrefab;

    public questEntry testDelivery;
    public int testDeliveryAmount;
    private List<DeliveryProgress> testDeliverys = new();

    private deliverySystem deliveryManager;

    public List<questEntry> allDeliveries;

    

    compass compass;


    dialogueManager manager; 
    GameObject player; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = FindFirstObjectByType<dialogueManager>();
        player = GameObject.FindGameObjectWithTag("Player");
        deliveryManager = FindFirstObjectByType<deliverySystem>();
        compass = FindFirstObjectByType<compass>();

        for (int i = 0; i < testDeliveryAmount; i++)
        {
            testDeliverys.Add(new DeliveryProgress(testDelivery));
        }

        foreach (var progress in testDeliverys)
        {
            Debug.Log(progress);
            if (progress.delivery.startImmediately)
            {
                SpawnPackageForDelivery(progress.delivery);
               
            }
        }
        foreach (var quest in allDeliveries)
        {
            var progress = new DeliveryProgress(quest);
            testDeliverys.Add(progress);

            // Spawn immediately-starting quests
            if (quest.startImmediately)
            {
                
                SpawnPackageForDelivery(quest);

                if (quest.runtimeMarker != null)
                {
                    var compassInstance = FindFirstObjectByType<compass>();
                    compassInstance.AddDeliveryMarker(quest.runtimeMarker);
                }
                /*
                var marker = MarkerRegistry.Instance.GetMarker(quest.packageMarkerID);
                if (marker != null)
                {
                    compass.AddDeliveryMarker(marker);
                    quest.runtimeMarker = marker;
                   
                }
                else
                {
                    Debug.LogWarning("Marker not found: " + quest.packageMarkerID);
                }*/
            }
            
        }


        UpdateDeliveryUI();
    }

    public void UpdateDeliveryUI()
    {
        //Destory old entries
        foreach (Transform child in deliveryListContent)
        {
            Destroy(child.gameObject);


        }
        foreach (var delivery in testDeliverys)
        {
            GameObject entry = Instantiate(deliveryEntrePrefab, deliveryListContent);
            TMP_Text deliveryNameText = entry.transform.Find("deliveryNameText").GetComponent<TMP_Text>();
            Transform objectiveList = entry.transform.Find("ObjectiveList");

            deliveryNameText.text = delivery.delivery.name;

            foreach(var objective in delivery.objectives)
            {
                GameObject objTextGo = Instantiate(objectiveTextPrefab, objectiveList);
                TMP_Text objText = objTextGo.GetComponent<TMP_Text>();
                objText.text = $"{objective.objectiveText} ({objective.currentAmount}/{objective.requiredAmount})";
            }


        }
    }

    public void MarkObjectiveCompleted(questEntry delivery)
    {
        var progress = testDeliverys.Find(d => d.delivery == delivery);
        if (progress == null) return;

        foreach (var obj in progress.objectives)
        {
            if (obj.type == ObjectiveType.pickupItem)
            {
                obj.currentAmount = obj.requiredAmount;
            }
        }
        testDeliverys.Remove(progress);

        UpdateDeliveryUI();
    }

    public void AddDelivery(questEntry newDelivery)
    {
        if (newDelivery == null)
        {
            Debug.LogWarning("Tried to add a null questEntry to delivery system.");
            return;
        }
        testDeliverys.Add(new DeliveryProgress(newDelivery));
        Debug.Log($"Added new delivery: {newDelivery.deliveryName}");
        UpdateDeliveryUI();
    }

    public void MarkObjectivePickedUp(questEntry delivery)
    {
        var progress = testDeliverys.Find(d => d.delivery == delivery);
        if (progress == null) return;

        foreach (var obj in progress.objectives)
        {
            if (obj.type == ObjectiveType.pickupItem)
            {
                obj.currentAmount = obj.requiredAmount; // Mark 1/1 picked up
            }
        }

        UpdateDeliveryUI();
    }

    public void SpawnPackageForDelivery(questEntry delivery)
    {

        if (delivery.deliverable == null)
        {
            Debug.LogWarning("Quest has no deliverable package prefab assigned.");
            return;
        }

        GameObject go;

        
       
        if (!delivery.deliverable.scene.IsValid()) 
        {
            go = Instantiate(delivery.deliverable );
        }
        else // It’s a SCENE object
        {
            go = delivery.deliverable;
            go.SetActive(true);
        }
        package pkg = go.GetComponent<package>();
        
        if (pkg != null)
        {
            pkg.sourceDelivery = delivery;
            pkg.deliveryNPC = delivery.deliveryGiver.GetComponent<npcSystem>();
        }

    }

    public Animator animator;
   
  
    void Update()
    {
        if (manager.dialogeActive)
        {
            phone.SetActive(false);
            phoneOpen = false;
        }
        else if (phoneOpen)
            phone.SetActive(true);
        else
            phone.SetActive(false);
        
    }

    public void OnPhone(InputAction.CallbackContext context)
    {
        if (phoneOpen == false)
            phoneOpen = true;
        else
            phoneOpen = false;

     }


}
