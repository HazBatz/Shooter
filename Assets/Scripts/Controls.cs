using UnityEngine;

namespace Shooter.Scripts
{
    public class Controls
    {
        private float last = float.NegativeInfinity;
        public bool IsSpamming(float fireRate) => Time.time - last < fireRate;
        public void Update() => last = Time.time;
    }
}