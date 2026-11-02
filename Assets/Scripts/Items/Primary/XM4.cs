using Shooter.Scripts;

namespace Items.Primary
{
    public class XM4 : Gun
    {
        public XM4()
        {
            ReserveAmmo = 60;
            CurrentAmmo = 30;
            ReloadTime = 3;
            MaxAmmo = 30;
            FireRate = 0.15f;

            IsGun = true;
            Name = "XM4";

            Damage = 20;
            Headshot = 40;
        }
    }
}