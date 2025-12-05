using UnityEngine;
using UnityEngine.InputSystem;

public class CameraRotate : MonoBehaviour
{
    public Transform cameraPivot;  
    public float rotateSpeed = 100f;

    private float horizontalInput;

    public void OnCameraHorizontal(InputAction.CallbackContext context)
    {
        horizontalInput = context.ReadValue<float>();
    }

    private void Update()
    {
        if (horizontalInput != 0)
        {
            cameraPivot.Rotate(Vector3.up, horizontalInput * rotateSpeed * Time.deltaTime);
        }
    }
}