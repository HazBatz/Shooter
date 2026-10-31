using UnityEngine;

namespace Shooter.Scripts
{
    public class Humanoid : Component
    {
        private int health;
        private int moveSpeed;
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
    }
}