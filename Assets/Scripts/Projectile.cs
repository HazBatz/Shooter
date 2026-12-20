using System.Collections;
using UnityEngine;

namespace Shooter.Scripts
{
    public abstract class Projectile : MonoBehaviour
    {
        private readonly int velocity;
        private readonly Color color;
        
        private readonly GameObject part = new GameObject();

        protected Projectile()
        {
            part.GetComponent<Renderer>().material.color = color;
            IEnumerator enumerator = StartCountdown();
        }

        private IEnumerator StartCountdown()
        {
            yield return new WaitForSeconds(5f);
            Destroy(gameObject);
        }
    }
}