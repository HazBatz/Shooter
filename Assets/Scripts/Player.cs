using UnityEngine;
using UnityEngine.InputSystem;

namespace Shooter.Scripts
{
    public class Player : MonoBehaviour
    {
        [SerializeField] InputActionReference moveAction;
        [SerializeField] InputActionAsset actions;
    
        private Rigidbody rb;
        private CapsuleCollider cc;
    
        private Vector2 moveInput;
        
        private readonly float moveSpeed = 5f;
        
        private const float JumpForce = 5f;
        private const int MaxHealth = 100;
        
        private int health = MaxHealth;
        private bool isCrouching;
        
        public int Health => health;

        void Start()
        {
            rb = GetComponent<Rigidbody>();
            cc = GetComponent<CapsuleCollider>();

            foreach (InputAction action in actions)
            {
                action.Enable();
            }
        }
    
        void Update()
        {
            moveInput = moveAction.action.ReadValue<Vector2>();

            Vector3 direction = new Vector3(moveInput.x, 0, moveInput.y);
            Vector3 velocity = direction * moveSpeed;

            velocity.y = rb.linearVelocity.y;
            rb.linearVelocity = velocity;
        }

        void OnJump()
        {
            if (!IsGrounded()) return;
            rb.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
        }

        void OnCrouch()
        {
            if (!IsGrounded()) return;
        
            isCrouching = !isCrouching;
            cc.height = isCrouching ? 1 : 2;
        }

        public void TakeDamage(int damage) => health -= damage;

        public void Heal(int amount)
        {
            if (health > MaxHealth) return;
            health += amount;
        }
    
        void OnDisable() => moveAction.action.Disable();
        void OnEnable() => moveAction.action.Enable();

        private bool IsGrounded() => Physics.Raycast(transform.position, Vector3.down, 1f);
    }
}