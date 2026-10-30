using UnityEngine;
using UnityEngine.InputSystem;

namespace Shooter.Scripts
{
    public class Look : MonoBehaviour
    {
        [SerializeField] InputActionReference lookAction;
        [SerializeField] Transform cameraTransform;
    
        private readonly float mouseSensitivity = 4f;
        private const float MinXRotation = -90f;
        private const float MaxXRotation = 90f;
    
        private float rotX;
        private Vector2 lookInput;

        void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
        }

        void Update()
        {
            lookInput = lookAction.action.ReadValue<Vector2>();

            float mouseX = lookInput.x * mouseSensitivity;
            float mouseY = lookInput.y * mouseSensitivity;
        
            rotX = Mathf.Clamp(rotX - mouseY, MinXRotation, MaxXRotation);
            cameraTransform.localRotation = Quaternion.Euler(rotX, 0, 0);
        
            transform.Rotate(Vector3.up * mouseX);
        }
    }
}