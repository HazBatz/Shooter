using UnityEngine;

namespace Shooter.Scripts
{
    public class Viewmodel : MonoBehaviour
    {
        private GameObject aimPart;
        private Animator animator;
    
        private void OnAim()
        {
            Camera.main.transform.position = Vector3.Lerp(Camera.main.transform.position, aimPart.transform.position, 0.5f * Time.deltaTime);
        }

        private void OnView()
        {
            
        }
    }
}