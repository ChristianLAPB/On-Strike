using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

//Code for the quest system was made following youyube tutorial: https://www.youtube.com/watch?v=_hA3y45P4Ow

[CreateAssetMenu(fileName = "questEntry", menuName = "Quests/Quest")]
public class questEntry : ScriptableObject
{
    public string deliveryID;
    public string deliveryName;
    public string deliveryGiverName;
    public string deliveryDescription;


    public bool startImmediately = false;


    public List<DeliveryObjective> objectives;

    //public GameObject packagePrefab;
    //public packageData packageData;

    public int deliveryGiverID;
   
    public GameObject deliverable;
    public GameObject deliveryGiver;
    public string deliverableLocation;
    public string deliveryGiverLocation;

    public float timeLimit;
    public float orderPickupLimit;
    public Color orderColor;
    public float orderDifficulty;

    public float rewardMoney;
    public Texture2D birdIcon;

    public string packageMarkerID;

    public DeliveryMarker runtimeMarker;

    public Transform spawnPoint;

    private void OnValidate()
    {
        if(string.IsNullOrEmpty(deliveryID))
        {
            deliveryID = deliveryName + Guid.NewGuid().ToString();
        }
    }

    public Color markerColor;

}
[System.Serializable]
public class DeliveryObjective
{
    public string objectiveID; //Match an object ID
    public string objectiveText;
    public ObjectiveType type;
    public int requiredAmount;
    public int currentAmount;

    public bool IsCompleted => currentAmount >= requiredAmount;

}

public enum ObjectiveType { pickupItem }

[System.Serializable]
public class DeliveryProgress
{
    public questEntry delivery;
    public List<DeliveryObjective> objectives;

    public DeliveryProgress(questEntry delivery)
    {
        this.delivery = delivery;
        objectives = new List<DeliveryObjective>();

        foreach (var obj in delivery.objectives)
        {
            objectives.Add(new DeliveryObjective
            {
                objectiveID = obj.objectiveID,
                objectiveText = obj.objectiveText,
                type = obj.type,
                requiredAmount = obj.requiredAmount,
                currentAmount = 0
            }

            );

        }
    }

    public bool IsCompleted => objectives.TrueForAll(x => x.IsCompleted);

    public string DeliveryID => delivery.deliveryID;


}