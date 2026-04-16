using UnityEngine;

public class itemPickUp : MonoBehaviour
{
    public GameObject itemPickedUp;

    public playerMovement playerMSound;

    public AudioSource audioSource;
    public AudioClip pickUp;

    void Start()
    {
        itemPickedUp.SetActive(false);
    }

    void Update()
    {
        if (playerMSound.pickUpPackage == true)
        {
            //audioSource.PlayOneShot(pickUp);

            //Debug.Log("item sound played");

            itemPickedUp.SetActive(true);

            Invoke(nameof(HideEffect), 1f);

            playerMSound.pickUpPackage = false;
        }
    }

    void HideEffect()
    {
        itemPickedUp.SetActive(false);
    }
}