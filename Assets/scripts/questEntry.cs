using System;
using UnityEngine;

[CreateAssetMenu(fileName = "questEntry", menuName = "Quests/Quest")]
public class questEntry : ScriptableObject
{
    public string deliveryID;
    public string deliveryName;
    public string deliveryGiverName;
    public string deliveryDescription;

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

    private void OnEnable()
    {
        if(string.IsNullOrEmpty(deliveryID))
        {
            deliveryID = deliveryName + Guid.NewGuid().ToString();
        }
    }
    [System.Serializable]
    public class QuestProgress
    {
        public questEntry delivery;

        public QuestProgress(questEntry delivery)
        {
            this.delivery = delivery;
        }
    }

}
