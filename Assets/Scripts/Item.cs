using UnityEngine;
using UnityEngine.UI;

public abstract class Item : MonoBehaviour
{
    protected Image Image;
    protected string Name;
    protected string Description;

    protected AudioClip EquipSound;
    protected AudioClip ViewSound;

    private void View()
    {
        
    }
}