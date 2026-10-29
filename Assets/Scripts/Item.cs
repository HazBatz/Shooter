using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    public abstract class Item : MonoBehaviour
    {
        public string Name1 => Name;

        protected Image Image;
        protected string Name;
        protected string Description;

        protected AudioClip EquipSound;
        protected AudioClip ViewSound;
        protected Viewmodel Viewmodel;

        private void OnView()
        {
            
        }
    }
}