using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Security.AccessControl;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Timeline;
using UnityEngine.UI;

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

    public Animator animator1;

    public int deliveriesCompleted = 0;
    public static int finalDeliveriesCompleted = 0;


    compass compass;

    public TMP_Text deliveryAmount;


    public float minSpawnDelay = 10f;
    public float maxSpawnDelay = 20f;

    private List<questEntry> pendingInstantDeliveries = new();
    private bool isSpawningDeliveries = false;


    private List<DeliveryProgress> pendingDeliveries = new();
    private List<DeliveryProgress> activeDeliveries = new();



    dialogueManager manager; 
    GameObject player; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = FindFirstObjectByType<dialogueManager>();
        player = GameObject.FindGameObjectWithTag("Player");
        deliveryManager = this;
        compass = FindFirstObjectByType<compass>();

        foreach(var quest in allDeliveries)
{
            var progress = new DeliveryProgress(quest);

            if (quest.startImmediately)
                pendingDeliveries.Add(progress); // will be staggered
            else
                testDeliverys.Add(progress);      // normal deliveries

        }

        /*
        // Build the list ONCE
        testDeliverys.Clear();

        // Add test deliveries
        for (int i = 0; i < testDeliveryAmount; i++)
        {
            testDeliverys.Add(new DeliveryProgress(testDelivery));
        }

        // Add all main deliveries
        foreach (var quest in allDeliveries)
        {
            testDeliverys.Add(new DeliveryProgress(quest));
        }

        // Now process startImmediately deliveries
        foreach (var progress in testDeliverys)
        {
            if (progress.delivery.startImmediately)
            {
                SpawnPackageForDelivery(progress.delivery);

                // Add marker for package
                var marker = MarkerRegistry.Instance.GetMarker(progress.delivery.packageMarkerID);
                if (marker != null)
                {
                    compass.AddDeliveryMarker(marker);
                    progress.delivery.runtimeMarker = marker;
                }
            }
        }
        */
        StartCoroutine(StaggerStartImmediateDeliveries());

        UpdateDeliveryUI();

    }

    [SerializeField] private float delayBetweenStarts = 10f; // seconds

    private void AddDeliveryMarkerForDelivery(questEntry delivery)
    {
        // Get the original scene marker from the registry
        var originalMarker = MarkerRegistry.Instance.GetMarker(delivery.packageMarkerID);
        if (originalMarker == null)
        {
            Debug.LogWarning("Marker not found: " + delivery.packageMarkerID);
            return;
        }

        // Instantiate a new copy in the scene
        DeliveryMarker runtimeMarker = Instantiate(originalMarker, originalMarker.transform.parent);

        // Assign it to the delivery
        delivery.runtimeMarker = runtimeMarker;

        // Add it to the compass
        compass.AddDeliveryMarker(runtimeMarker);
    }

    private IEnumerator StaggerStartImmediateDeliveries()
    {
        while (pendingDeliveries.Count > 0)
        {
            var next = pendingDeliveries[0];
            pendingDeliveries.RemoveAt(0);

            activeDeliveries.Add(next);
            testDeliverys.Add(next); // add to main list for UI

            // Spawn package
            SpawnPackageForDelivery(next.delivery);

            // Show the marker when it becomes available
            var marker = MarkerRegistry.Instance.GetMarker(next.delivery.packageMarkerID);
            if (marker != null)
            {
                compass.AddDeliveryMarker(marker);
                next.delivery.runtimeMarker = marker;
            }
            else
            {
                Debug.LogWarning("Marker not found: " + next.delivery.packageMarkerID);
            }

            // Update UI
            UpdateDeliveryUI();

            yield return new WaitForSeconds(delayBetweenStarts);
        }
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

            deliveryNameText.text = delivery.delivery.deliveryName;

            Image colorBlock = entry.transform.Find("deliveryNameText/colorBlock")?.GetComponent<Image>();
            if (colorBlock != null)
            {
                Debug.Log("colorBlock found!");
                colorBlock.color = delivery.delivery.markerColor;
            }
            else
            {
                Debug.Log("colorBlock not found!");
            }
            foreach (var objective in delivery.objectives)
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
        deliveriesCompleted += 1;
        finalDeliveriesCompleted = deliveriesCompleted;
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
        else // It�s a SCENE object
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

   
   
  
    void Update()
    {
        if (manager.dialogeActive)
        {
            phone.SetActive(false);
            phoneOpen = false;
            animator1.SetBool("isOpen", false);
        }
        else if (phoneOpen)
        {
            phone.SetActive(true);
            animator1.SetBool("isOpen", true);
        }
        else
        {
            phone.SetActive(false);
            animator1.SetBool("isOpen", false);
        }


        deliveryAmount.text = "Deliveries completed: " + deliveriesCompleted.ToString();


    }

    public void OnPhone(InputAction.CallbackContext context)
    {
        if (phoneOpen == false)
            phoneOpen = true;
        else
            phoneOpen = false;

     }


}
