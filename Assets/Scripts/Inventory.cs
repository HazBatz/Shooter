using UnityEngine;

public class Inventory : MonoBehaviour
{
    private static string[] categories = {"Primary", "Secondary", "Melee", "Utility"};
    private Item[] Items {get; set;}
    private int CurrentSlot {get; set;}

    void Start()
    {
        Items = new Item[categories.Length];
    }

    public Item IncrementSlot() => Items[CurrentSlot++];
    public Item DecrementSlot() => Items[CurrentSlot--];

    private Item OnFirst() => Items[CurrentSlot = 0];
    private Item OnSecond() => Items[CurrentSlot = 1];
    private Item OnThird() => Items[CurrentSlot = 2];
    private Item OnFourth() => Items[CurrentSlot = 3];
}