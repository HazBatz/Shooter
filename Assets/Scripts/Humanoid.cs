using UnityEngine;

namespace Shooter.Scripts
{
    public class Humanoid : Component
    {
        private int health;
        private readonly float moveSpeed;
        
        private bool isCrouching;
        
        private const int MaxHealth = 100;
        
        public void TakeDamage(int damage)
        {
            health -= damage;
        }

        public void Heal(int amount)
        {
            if (health > MaxHealth) return;

            health += amount;
        }

        public int Crouch()
        {
            isCrouching = !isCrouching;
            return isCrouching ? 1 : 2;
        }

        public void Jump()
        {
            if (!IsGrounded()) return;
        }
        
        private bool IsGrounded() => Physics.Raycast(transform.position, Vector3.down, 0.1f);
    }
}