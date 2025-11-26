using UnityEngine;

[System.Serializable]
public class Dialogue
{
    public string name;
    [TextArea(3, 10)]
    public string[] sentences;
    public bool giveQuest;
   // public int deliveryInProgressIndex;
    //public int questCompletedIndex;

    public questEntry delivery; 
}
