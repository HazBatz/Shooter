using TMPro;
using UnityEngine;

namespace UI
{
    public class HUD : MonoBehaviour
    {
        public static void OnShoot(int ammo)
        {
            TextMeshProUGUI current = GameObject.Find("Ammo").GetComponent<TextMeshProUGUI>();
            current.text = ammo.ToString();
        }

        public static void OnReload(int currentAmmo, int reserveAmmo)
        {
            TextMeshProUGUI current = GameObject.Find("Ammo").GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI reserve = GameObject.Find("Reserve").GetComponent<TextMeshProUGUI>();
        
            current.text = currentAmmo.ToString();
            reserve.text = reserveAmmo.ToString();
        }

        public static void OnEquip(string name, bool isGun, int currentAmmo = 0, int reserveAmmo = 0)
        {
            TextMeshProUGUI item = GameObject.Find("Item").GetComponent<TextMeshProUGUI>();
            item.text = name;

            switch (isGun)
            {
                case true:
                    EnableAmmoUI(currentAmmo, reserveAmmo);
                    break;
                case false:
                    DisableAmmoUI();
                    break;
            }
        }

        private static void EnableAmmoUI(int currentAmmo, int reserveAmmo)
        {
            TextMeshProUGUI current = GameObject.Find("Ammo").GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI reserve = GameObject.Find("Reserve").GetComponent<TextMeshProUGUI>();
            
            current.enabled = true;
            reserve.enabled = true;

            current.text = currentAmmo.ToString();
            reserve.text = reserveAmmo.ToString();
        }

        private static void DisableAmmoUI()
        {
            TextMeshProUGUI current = GameObject.Find("Ammo").GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI reserve = GameObject.Find("Reserve").GetComponent<TextMeshProUGUI>();
            
            current.enabled = false;
            reserve.enabled = false;
        }
    }
}