using UnityEngine;
using UnityEngine.UI;

public abstract class Item : MonoBehaviour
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