using UnityEngine;

public class itemPickUp : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject itemPickedUp;

    public playerMovement playerMSound;
    void Start()
    {
        itemPickedUp.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (playerMSound.pickUpPackage == true)
        {
           // if (itemPickedUp != null)
            {
                itemPickedUp.SetActive(true);
                Debug.Log("item sound played");
            }
        }
        else
        {
          //  if (itemPickedUp != null)
            {
                itemPickedUp.SetActive(false);
                Debug.Log("item sound not played");
            }
            
        }
    }
}
