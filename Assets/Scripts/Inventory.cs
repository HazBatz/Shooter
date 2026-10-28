using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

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
        foreach (string category in categories) {_categories.Add(category);}
        Items = new Item[_categories.Count];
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

    private void OnEquip(InputAction.CallbackContext context)
    {
        InputControl control = context.control;
        Debug.Log(control.name);
    }
}