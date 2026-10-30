using Items;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Shooter.Scripts
{
    public class Inventory : MonoBehaviour
    {
        [SerializeField] InputActionReference scroll;
        [SerializeField] PlayerInput playerInput;
    
        private readonly string[] categories = {"Primary", "Secondary", "Melee", "Utility"};
        private readonly ArrayList _categories = new ArrayList();
        private Item[] Items {get; set;}
        private int CurrentSlot {get; set;}
    
        private const int MaxSlot = 3;
        private const int MinSlot = 0;

        void Start()
        {
            foreach (string category in categories) {_categories.Add(category);}
            Items = new Item[_categories.Count];

            Items[0] = new XM4();
            Items[2] = new Sword();
            Items[3] = new Grenade();
        }

        void OnScroll()
        {
            Vector2 scrollDir = scroll.action.ReadValue<Vector2>();

            switch (scrollDir.y)
            {
                case < 0:
                    IncrementSlot();
                    break;
                case > 0:
                    DecrementSlot();
                    break;
            }
        }
        
        void OnEquip()
        {
            var control = playerInput.actions["Equip"].activeControl;
            if (CurrentSlot == Int32.Parse(control.name) - 1) return;
            
            CurrentSlot = Int32.Parse(control.name) - 1;

            Item item = Items[CurrentSlot];
            HUD.OnEquip(item.Name1, item.IsGun1);
        }

        private Item IncrementSlot()
        {
            CurrentSlot++;

            if (CurrentSlot > MaxSlot) CurrentSlot = MinSlot;
            return Items[CurrentSlot];
        }

        private Item DecrementSlot()
        {
            CurrentSlot--;

            if (CurrentSlot < MinSlot) CurrentSlot = MaxSlot;
            return Items[CurrentSlot];
        }
    }
}