using TMPro;
using UnityEngine;

namespace Shooter.Scripts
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
            TextMeshProUGUI current = GameObject.Find("Ammo").GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI reserve = GameObject.Find("Reserve").GetComponent<TextMeshProUGUI>();
            
            item.text = name;

            if (isGun)
            {
                current.text = currentAmmo.ToString();
                reserve.text = reserveAmmo.ToString();
            }
            else
            {
                current.enabled = false;
                reserve.enabled = false;
            }
        }
    }
}