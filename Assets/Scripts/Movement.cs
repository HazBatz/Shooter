using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] float jumpForce = 5f;
    [SerializeField] float walkSpeed = 5f;

    [SerializeField] float groundDistance = 0.4f;
    [SerializeField] bool isCrouching = false;

    [SerializeField] Transform groundCheck;
    [SerializeField] LayerMask groundMask;

    private Rigidbody rb;

    private PlayerInput playerInput;
    private Vector2 moveInput;

    private CapsuleCollider capsule;

    [SerializeField] InputActionReference moveAction;

    void OnEnable() => moveAction.action.Enable();
    void OnDisable() => moveAction.action.Disable();

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerInput = GetComponent<PlayerInput>();
        capsule = GetComponent<CapsuleCollider>();
    }
    
    void Update() => moveInput = moveAction.action.ReadValue<Vector2>();

    void FixedUpdate()
    {
        Vector3 direction = new Vector3(moveInput.x, 0f, moveInput.y);

        Vector3 velocity = direction * walkSpeed;
        velocity.y = rb.linearVelocity.y;   // keep gravity/jump intact
        rb.linearVelocity = velocity;
    }

    void OnJump()
    {
        if (IsGrounded())
        {
            rb.AddForce(new Vector3(0, jumpForce, 0), ForceMode.Impulse);
        }
    }

    private bool IsGrounded()
    {
        return Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
    }

    void OnCrouch()
    {
        isCrouching = !isCrouching;
        capsule.height = isCrouching ? 1 : 2;
    }
}