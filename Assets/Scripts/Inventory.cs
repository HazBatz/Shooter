using System;
using System.Collections;
using System.Collections.Generic;
using Items.Melee;
using Items.Primary;
using Items.Utility;
using UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Shooter.Scripts
{
    public class Inventory : MonoBehaviour
    {
        [SerializeField] InputActionReference scroll;
        [SerializeField] PlayerInput playerInput;
        
        [SerializeField] XM4 xm4;
        [SerializeField] Sword sword;
        [SerializeField] Grenade grenade;
    
        private static readonly string[] categories = {"Primary", "Secondary", "Melee", "Utility"};
        private static readonly ArrayList _categories = new ArrayList();
        
        private Item[] Items {get; set;}
        private int CurrentSlot {get; set;}
    
        private const int MaxSlot = 3;
        private const int MinSlot = 0;
        
        private Item CurrentItem => Items[CurrentSlot];

        void Start()
        {
            foreach (string category in categories) {_categories.Add(category);}
            Items = new Item[_categories.Count];

            Items[0] = xm4;
            Items[2] = sword;
            Items[3] = grenade;
        }

        void OnScroll()
        {
            Vector2 scrollDir = scroll.action.ReadValue<Vector2>();

            switch (scrollDir.y)
            {
                case > 0:
                    IncrementSlot();
                    break;
                case < 0:
                    DecrementSlot();
                    break;
            }

            if (CurrentItem is Gun g)
            {
                Debug.Log(g.CurrentAmmo);
                HUD.OnEquip(g.Name1, g.IsGun1, g.CurrentAmmo, g.ReserveAmmo1);
            }
            else
            {
                HUD.OnEquip(CurrentItem.Name1, CurrentItem.IsGun1);
            }
        }
        
        void OnEquip()
        {
            var control = playerInput.actions["Equip"].activeControl;
            if (CurrentSlot == Int32.Parse(control.name) - 1) return;
            
            CurrentSlot = Int32.Parse(control.name) - 1;
            
            if (CurrentItem is Gun g)
            {
                HUD.OnEquip(g.Name1, g.IsGun1, g.CurrentAmmo, g.ReserveAmmo1);
                Debug.Log(System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(g));
            }
            else
            {
                HUD.OnEquip(CurrentItem.Name1, CurrentItem.IsGun1);
            }
        }

        private void IncrementSlot()
        {
            CurrentSlot++;
            if (CurrentSlot > MaxSlot) CurrentSlot = MinSlot;
        }

        private void DecrementSlot()
        {
            CurrentSlot--;
            if (CurrentSlot < MinSlot) CurrentSlot = MaxSlot;
        }
    }
}