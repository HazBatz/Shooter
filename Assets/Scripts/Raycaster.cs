using UnityEngine;

namespace Shooter.Scripts
{
    public class Raycaster : MonoBehaviour
    {
        public static void Raycast()
        {
            RaycastHit hit;
        
            bool hasHit = Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit);
            if (!hasHit) return;

            if (!hit.transform.gameObject.CompareTag("Player")) return;
            Player player = hit.transform.gameObject.GetComponent<Player>();
        }
    }
}