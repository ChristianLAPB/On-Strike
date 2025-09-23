using UnityEngine;

public class rollerSKating : MonoBehaviour
{
    public GameObject rolling;

    private Vector2 leftJoyStick;
    private Vector2 rightJoyStick;

    void Start()
    {
        rolling.SetActive(false);
    }

    void Update()
    {
        if (leftJoyStick.y > 0.1 && rightJoyStick.y > 0.1) {
            rolling.SetActive(true);
        }
        else if (leftJoyStick.y < -0.5 && rightJoyStick.y < -0.5) {
            rolling.SetActive(true);
        }
        else {
            rolling.SetActive(false);
        }
    }
}
