using System.Linq;
using UnityEngine;

public class Player : MonoBehaviour
{
    private string[] inventory;
    private string currentItem;
    
    void Equip(string item)
    {
        if (!inventory.Contains(item)) return;
        
        currentItem = item;
    }
}