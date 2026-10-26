using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] InputActionReference scroll;
    
    private Inventory inventory;

    void Start()
    {
        inventory = gameObject.AddComponent<Inventory>();
    }

    void OnScroll()
    {
        Vector2 scrollDir = scroll.action.ReadValue<Vector2>();

        switch (scrollDir.y)
        {
            case < 0:
                inventory.IncrementSlot();
                break;
            case > 0:
                inventory.DecrementSlot();
                break;
        }
    }
}