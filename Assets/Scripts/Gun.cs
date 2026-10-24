using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class Gun : MonoBehaviour
{
    private Coroutine reloadCoroutine;
    
    private bool isReloading;
    private bool isShooting;
    private int spentAmmo;
    
    protected int ReserveAmmo;
    protected int CurrentAmmo;
    protected int ReloadTime;
    protected int MaxAmmo;
    
    protected float FireRate;

    private IEnumerator OnShoot()
    {
        if (CurrentAmmo <= 0 && isReloading || CurrentAmmo <= 0 && ReserveAmmo <= 0 || CurrentAmmo > MaxAmmo) yield break;
        if (CurrentAmmo <= 0 && ReserveAmmo > 0 && !isReloading) StartReloadCoroutine();
        if (CurrentAmmo > 0 && isReloading) CancelReload();

        isShooting = true;

        while (CurrentAmmo > 0)
        {
            if (CurrentAmmo <= 0 && ReserveAmmo > 0 && !isReloading) StartReloadCoroutine();
            
            yield return new WaitForSeconds(FireRate);
        
            CurrentAmmo--;
            spentAmmo++;
        
            HUD.OnShoot(CurrentAmmo);
        }
    }

    private IEnumerator OnReload()
    {
        if (ReserveAmmo <= 0 || isReloading) yield break;
        
        isReloading = true;
        isShooting = false;
        
        int ammoToReload = math.min(spentAmmo, ReserveAmmo);
        yield return new WaitForSeconds(ReloadTime);
        
        CurrentAmmo += ammoToReload;
        ReserveAmmo -= ammoToReload;
        spentAmmo = 0;
        
        HUD.OnReload(CurrentAmmo, ReserveAmmo);

        isReloading = false;
    }
    
    private void StartReloadCoroutine() => reloadCoroutine = StartCoroutine(OnReload());

    private void CancelReload()
    {
        isReloading = false;
        isShooting = true;
        StopCoroutine(reloadCoroutine);
    }

    private void View()
    {
        
    }

    private void Aim()
    {
        
    }

    private void OnShootEnded()
    {
        isShooting = false;
    }

    private void Update()
    {
        if(!isShooting) return;
        
        IEnumerator enumerator = OnShoot();
    }
}