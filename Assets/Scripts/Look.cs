using UnityEngine;
using UnityEngine.InputSystem;

public class Look : MonoBehaviour
{
    [SerializeField] Transform cameraTransform;
    [SerializeField] InputActionReference lookAction;
    
    private Vector2 delta;

    private float rotX;
    private const float MouseSensitivity = 2f;
    
    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        delta = lookAction.action.ReadValue<Vector2>();
        
        float mouseX = delta.x * MouseSensitivity;
        float mouseY = delta.y * MouseSensitivity;
        
        rotX = Mathf.Clamp(rotX - mouseY, -90, 90);
        
        cameraTransform.localRotation = Quaternion.Euler(rotX, 0, 0);
        transform.Rotate(Vector3.up * mouseX);
    }
    
    void OnEnable() => lookAction.action.Enable();
    void OnDisable() => lookAction.action.Disable();
}