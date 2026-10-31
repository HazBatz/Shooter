using System.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Shooter.Scripts
{
    public class Gun : Item
    {
        private Coroutine reloadCoroutine;
    
        private bool isReloading;
        private bool isShooting;
        private bool isAiming;
    
        private int spentAmmo;
    
        protected int ReserveAmmo;
        protected int CurrentAmmo;
        protected int ReloadTime;
        protected int MaxAmmo;
        protected int damage;
        protected int headshot;
    
        protected float FireRate;

        void Start()
        {
            Viewmodel = gameObject.AddComponent<Viewmodel>();
        }

        protected Gun() {}

        private IEnumerator OnShoot()
        {
            if (CurrentAmmo <= 0 && isReloading || CurrentAmmo <= 0 && ReserveAmmo <= 0 || CurrentAmmo > MaxAmmo) yield break;
            if (CurrentAmmo <= 0 && ReserveAmmo > 0 && !isReloading) OnReload();
            if (isReloading) CancelReload();

            isShooting = true;

            while (isShooting)
            {
                if (isReloading && CurrentAmmo <= 0) {while (isReloading) { yield return new WaitForSeconds(Time.deltaTime); }}
                if (CurrentAmmo <= 0 && isReloading || CurrentAmmo <= 0 && ReserveAmmo <= 0 || CurrentAmmo > MaxAmmo) yield break;
                if (CurrentAmmo <= 0 && ReserveAmmo > 0) OnReload();
                if (CurrentAmmo > 0 && isReloading) CancelReload();
            
                yield return new WaitForSeconds(FireRate);
        
                CurrentAmmo--;
                spentAmmo++;
            
                Constants.controls.Update();
                HUD.OnShoot(CurrentAmmo);
                Raycaster.Raycast(damage);
            
                if (CurrentAmmo <= 0 && ReserveAmmo > 0) OnReload();
            }
        }

        private IEnumerator ReloadCoroutine()
        {
            isReloading = true;
        
            int ammoToReload = math.min(spentAmmo, ReserveAmmo);
            yield return new WaitForSeconds(ReloadTime);
        
            CurrentAmmo += ammoToReload;
            ReserveAmmo -= ammoToReload;
            spentAmmo = 0;
        
            HUD.OnReload(CurrentAmmo, ReserveAmmo);

            isReloading = false;
        }

        private void OnReload()
        {
            if (isReloading || ReserveAmmo <= 0) return;
            reloadCoroutine = StartCoroutine(ReloadCoroutine());
        }

        private void CancelReload()
        {
            isReloading = false;
            isShooting = true;
            StopCoroutine(reloadCoroutine);
        }

        private void OnAim()
        {
            isAiming = !isAiming;
        }

        private void OnShootEnded() => isShooting = false;
    }
}