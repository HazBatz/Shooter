using UnityEngine;

namespace Shooter.Scripts
{
    public static class Raycaster
    {
        public static void Raycast(int damage)
        {
            RaycastHit hit;
        
            bool hasHit = Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit);
            if (!hasHit) return;

            if (!hit.transform.gameObject.CompareTag("Player")) return;
            
            Debug.Log(hit.transform.name);
            
            Player player = hit.transform.gameObject.GetComponent<Player>();
            
            player.TakeDamage(damage);
        }
    }
}