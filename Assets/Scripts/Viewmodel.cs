using UnityEngine;

namespace Game
{
    public class Viewmodel : ScriptableObject
    {
        private GameObject aimPart;
    
        protected void Aim(bool isAiming)
        {
            Camera.main.transform.position = Vector3.Lerp(Camera.main.transform.position, aimPart.transform.position, 0.5f * Time.deltaTime);
        }

        private void View()
        {
        
        }
    }
}