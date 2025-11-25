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

    public GameObject phone;
    public bool phoneOpen = false;

    public Transform deliveryListContent;
    public GameObject deliveryEntrePrefab;
    public GameObject objectiveTextPrefab;

    public questEntry testDelivery;
    public int testDeliveryAmount;
    private List<DeliveryProgress> testDeliverys = new();


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int i = 0; i < testDeliveryAmount; i++)
        {
            testDeliverys.Add(new DeliveryProgress(testDelivery));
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
    // Update is called once per frame
    void Update()
    {
        if (phoneOpen)
        {

            phone.SetActive(true);
        }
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
