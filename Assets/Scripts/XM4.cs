using UnityEngine.UI;

public class XM4 : Gun
{
    private XM4(Image image, string name, string description) : base(image, name, description)
    {
        ReserveAmmo = 60;
        CurrentAmmo = 30;
        ReloadTime = 3;
        MaxAmmo = 30;
        FireRate = 0.15f;
    }
}