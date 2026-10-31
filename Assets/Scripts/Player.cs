using UnityEngine;

namespace Shooter.Scripts
{
    public class Player : CapsuleCollider
    {
        private Humanoid humanoid;

        protected Player()
        {
            humanoid = gameObject.AddComponent<Humanoid>();
        }
    }
}