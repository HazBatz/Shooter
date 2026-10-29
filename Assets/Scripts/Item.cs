using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    public abstract class Item : MonoBehaviour
    {
        public string Name1 => Name;
        public bool IsGun1 => IsGun;

        protected Image Image;
        protected string Name;
        protected string Description;

        protected bool IsGun;

        protected AudioClip EquipSound;
        protected AudioClip ViewSound;
        protected Viewmodel Viewmodel;

        private void OnView()
        {
            
        }
    }
}