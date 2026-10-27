using System.Collections;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    private readonly string[] categories = {"Primary", "Secondary", "Melee", "Utility"};
    private readonly ArrayList _categories;
    private Item[] Items {get; set;}
    private int CurrentSlot {get; set;}
    
    private const int MaxSlot = 3;
    private const int MinSlot = 0;

    void Start()
    {
        Items = new Item[_categories.Count];
        foreach (string category in categories) {_categories.Add(category);}
    }

    public Item IncrementSlot()
    {
        CurrentSlot++;

        if (CurrentSlot > MaxSlot) CurrentSlot = MinSlot;
        return Items[CurrentSlot];
    }

    public Item DecrementSlot()
    {
        CurrentSlot--;

        if (CurrentSlot < MinSlot) CurrentSlot = MaxSlot;
        return Items[CurrentSlot];
    }

    private void OnFirst()
    {
        Item item = Items[CurrentSlot = 0];
        HUD.OnEquip(item.Name1);
    }

    private void OnEquip(Item item)
    {
        CurrentSlot = _categories.IndexOf(item.Name1);
    }
    
    private Item OnSecond() => Items[CurrentSlot = 1];
    private Item OnThird() => Items[CurrentSlot = 2];
    private Item OnFourth() => Items[CurrentSlot = 3];
}