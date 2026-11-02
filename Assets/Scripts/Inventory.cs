using System;
using System.Collections;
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
    
        private static readonly string[] categories = {"Primary", "Secondary", "Melee", "Utility"};
        private static readonly ArrayList _categories = new ArrayList();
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
            
            Item item = scrollDir.y > 0 ? IncrementSlot() : DecrementSlot();

            if (item.IsGun1)
            {
                Gun g = (Gun) item;
                Debug.Log(g.CurrentAmmo1);
                HUD.OnEquip(g.Name1, g.IsGun1, g.CurrentAmmo1, g.ReserveAmmo1);
            }
            else
            {
                HUD.OnEquip(item.Name1, item.IsGun1);
            }
        }
        
        void OnEquip()
        {
            var control = playerInput.actions["Equip"].activeControl;
            if (CurrentSlot == Int32.Parse(control.name) - 1) return;
            
            CurrentSlot = Int32.Parse(control.name) - 1;

            Item item = Items[CurrentSlot];
            
            if (item.IsGun1)
            {
                Gun g = (Gun) item;
                Debug.Log(g.CurrentAmmo1);
                HUD.OnEquip(g.Name1, g.IsGun1, g.CurrentAmmo1, g.ReserveAmmo1);
            }
            else
            {
                HUD.OnEquip(item.Name1, item.IsGun1);
            }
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