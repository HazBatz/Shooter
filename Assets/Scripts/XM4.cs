using UnityEngine.UI;

public class XM4 : Gun
{
    private XM4()
    {
        ReserveAmmo = 60;
        CurrentAmmo = 30;
        ReloadTime = 3;
        MaxAmmo = 30;
        FireRate = 0.15f;
        
        Name = "XM4";
    }
}