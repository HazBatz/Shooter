using UnityEngine;

public class Inventory : MonoBehaviour
{
    private string[] categories = {"Primary", "Secondary", "Melee", "Utility"};
    private string[] items;
    private byte CurrentSlot {get; set;}

    private void IncrementSlot() => CurrentSlot += 1;
    private void DecrementSlot() => CurrentSlot -= 1;

    private void OnFirstSlot()
    {
        
    }

    private void OnSecondSlot()
    {
        
    }

    private void OnThirdSlot()
    {
        
    }

    private void OnFourthSlot()
    {
        
    }
}