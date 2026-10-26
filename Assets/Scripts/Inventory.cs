using UnityEngine;

public class Inventory : MonoBehaviour
{
    private string[] categories = {"Primary", "Secondary", "Melee", "Utility"};
    private Item[] items {get; set;}
    private int CurrentSlot {get; set;}

    void Start()
    {
        items = new Item[categories.Length];
    }

    public Item IncrementSlot() => items[CurrentSlot++];
    public Item DecrementSlot() => items[CurrentSlot--];

    private Item OnFirst() => items[CurrentSlot = 0];
    private Item OnSecond() => items[CurrentSlot = 1];
    private Item OnThird() => items[CurrentSlot = 2];
    private Item OnFourth() => items[CurrentSlot = 3];
}