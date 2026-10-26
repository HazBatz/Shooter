using UnityEngine;

public class Inventory : MonoBehaviour
{
    private string[] categories = {"Primary", "Secondary", "Melee", "Utility"};
    private Item[] items {get; set;}
    private int CurrentSlot {get; set;}

    private Item IncrementSlot() => items[CurrentSlot++];
    private Item DecrementSlot() => items[CurrentSlot--];

    private Item OnFirstSlot() => items[CurrentSlot = 0];
    private Item OnSecondSlot() => items[CurrentSlot = 1];
    private Item OnThirdSlot() => items[CurrentSlot = 2];
    private Item OnFourthSlot() => items[CurrentSlot = 3];
}