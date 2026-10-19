using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLook : MonoBehaviour
{
    private float mouseSensitivity = 400f;
    private float rotX = 0fgit ;
    
    private Vector2 lookInput;
    
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        float mouseX = lookInput.x * mouseSensitivity * Time.deltaTime;
        float mouseY = lookInput.y * mouseSensitivity * Time.deltaTime;

        rotX -= mouseY;
        rotX = Mathf.Clamp(rotX, -90f, 90f);
        
        Camera.main.transform.localRotation = Quaternion.Euler(0f, rotX, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }
    
    void OnLook(InputValue lookValue)
    {
        lookInput = lookValue.Get<Vector2>();
    }
}