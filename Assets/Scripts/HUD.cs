using TMPro;
using UnityEngine;

namespace Game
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

        public static void OnEquip(string name)
        {
            TextMeshProUGUI item = GameObject.Find("Item").GetComponent<TextMeshProUGUI>();
            item.text = name;
        }
    }
}