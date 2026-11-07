using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using UI;

namespace Shooter.Scripts
{
    public class Gun : Item
    {
        private Coroutine reloadCoroutine;
        private Coroutine[] coroutines;

        private bool isReloading;
        private bool isShooting;
        private bool isAiming;

        private int spentAmmo;

        protected int ReserveAmmo;
        protected int ReloadTime;
        protected int Headshot;
        protected int MaxAmmo;
        protected int Damage;

        protected float FireRate;

        public int ReserveAmmo1 => ReserveAmmo;
        public int CurrentAmmo {get; protected set;}

        private float lastTime = float.NegativeInfinity;
        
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
            
                HUD.OnShoot(CurrentAmmo);
                Raycaster.Raycast(Damage);
            
                if (Time.time - lastTime < FireRate) {lastTime = Time.time; yield break;};
                if (CurrentAmmo <= 0 && ReserveAmmo > 0) OnReload();
                
                lastTime = Time.time;
            }
            
            if (Time.time - lastTime < FireRate) {lastTime = Time.time; yield break;};
            lastTime = Time.time;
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

        private void OnShootEnded() => isShooting = false;
    }
}