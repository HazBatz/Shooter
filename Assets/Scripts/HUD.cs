using TMPro;
using UnityEngine;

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
        
        current.text = reserveAmmo.ToString();
        reserve.text = currentAmmo.ToString();
    }
}