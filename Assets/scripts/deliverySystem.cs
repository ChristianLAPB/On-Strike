using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class deliverySystem : MonoBehaviour
{

    public GameObject phone;
    public bool phoneOpen = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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
