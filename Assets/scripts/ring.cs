using UnityEngine;

public class ring : MonoBehaviour
{

    public moveTutorial moveTutorial_;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("1223132Went through Ring!!");
        // Check if the entering object has a specific tag
        if (other.CompareTag("Player"))
        {
            Debug.Log("Went through Ring!!");
            moveTutorial_.turnRingNum += 1;
            
        }
    }


}
