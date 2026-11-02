using UnityEngine;

namespace Shooter.Scripts
{
    public class Viewmodel : MonoBehaviour
    {
        private GameObject aimPart;
        private Animator animator;

        private bool isAiming;
        private Vector3 camPos;

        void Start()
        {
            
        }

        private void OnAim()
        {
            isAiming = !isAiming;
        }

        private void OnView()
        {
            
        }
    }
}