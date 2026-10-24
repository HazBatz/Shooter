using UnityEngine;
using UnityEngine.UI;

abstract class Item : ScriptableObject
{
    protected Image Image;
    protected string Name;
    protected string Description;

    protected Item(Image image, string name, string description)
    {
        Image = image;
        Name = name;
        Description = description;
    }
}