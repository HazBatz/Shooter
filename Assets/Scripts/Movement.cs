using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    private float speed = 5f;
    private const float JumpForce = 5f;
    private const float Radius = 0.4f;

    private bool isCrouching = false;
    
    private Rigidbody rb;
    private Vector3 moveInput;
    private CapsuleCollider capsule;

    [SerializeField] InputActionReference moveAction;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] Transform groundCheck;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();
    }

    void Update()
    {
        moveInput = moveAction.action.ReadValue<Vector2>();
        
        Vector3 direction = new Vector3(moveInput.x, 0, moveInput.y);
        Vector3 velocity = direction * speed;
        
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;
    }

    void OnJump()
    {
        if (!IsGrounded()) {return;}
        rb.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
    }

    void OnEnable() => moveAction.action.Enable();
    void OnDisable() => moveAction.action.Disable();

    void OnCrouch()
    {
        isCrouching = !isCrouching;
        capsule.height = isCrouching ? 1 : 2;
    }

    private bool IsGrounded()
    {
        return Physics.CheckSphere(groundCheck.position, Radius, groundLayer);
    }
}