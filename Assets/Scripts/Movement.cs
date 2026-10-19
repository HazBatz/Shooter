using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{ 
    [SerializeField] InputActionReference moveAction;
    [SerializeField] LayerMask groundMask;

    [SerializeField] Transform bottom;

    private bool isCrouching;
    
    private const float RADIUS = 0.4f;
    private float speed = 5f;
    private float jumpForce = 5f;

    private PlayerInput playerInput;
    
    private Rigidbody rb;
    private CapsuleCollider capsule;
    
    private Vector2 moveInput;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();
    }

    void OnEnable() => moveAction.action.Enable();
    void OnDisable() => moveAction.action.Disable();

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
        rb.AddForce(new Vector3(0, jumpForce, 0), ForceMode.Impulse);
    }

    void OnCrouch()
    {
        isCrouching = !isCrouching;
        capsule.height = isCrouching ? 1 : 2;
    }

    private bool IsGrounded()
    {
        return Physics.CheckSphere(bottom.position, RADIUS, groundMask);
    }
}
