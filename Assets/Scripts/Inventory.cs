using UnityEngine;

public class Inventory : MonoBehaviour
{
    private string[] categories = {"Primary", "Secondary", "Melee", "Utility"};
    private string[] items;
    private int CurrentSlot {get; set;}

    private void IncrementSlot() => CurrentSlot += 1;
    private void DecrementSlot() => CurrentSlot -= 1;

    private void OnFirstSlot()
    {
        CurrentSlot = 1;
    }

    private void OnSecondSlot()
    {
        CurrentSlot = 2;
    }

    private void OnThirdSlot()
    {
        
    }

    private void OnFourthSlot()
    {
        
    }
}