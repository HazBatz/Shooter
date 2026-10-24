using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class Gun : MonoBehaviour
{
    private Coroutine reloadCoroutine;
    
    private bool isReloading;
    private int spentAmmo;
    
    protected int ReserveAmmo;
    protected int CurrentAmmo;
    protected int ReloadTime;
    protected int MaxAmmo;
    
    protected float FireRate;

    private IEnumerator OnShoot()
    {
        if (CurrentAmmo <= 0 && ReserveAmmo > 0 && !isReloading) StartReloadCoroutine();
        if (CurrentAmmo <= 0 && ReserveAmmo <= 0) yield break;
        
        yield return new WaitForSeconds(FireRate);
        
        CurrentAmmo--;
        spentAmmo++;
        
        HUD.OnShoot(CurrentAmmo);

        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out RaycastHit hit))
        {
            Debug.Log("Hit " + hit.transform.name);
        }
    }

    private IEnumerator OnReload()
    {
        if (ReserveAmmo <= 0 || isReloading) yield break;
        isReloading = true;
        
        int ammoToReload = math.min(spentAmmo, ReserveAmmo);
        yield return new WaitForSeconds(ReloadTime);
        
        CurrentAmmo += ammoToReload;
        ReserveAmmo -= ammoToReload;
        
        HUD.OnReload(CurrentAmmo, ReserveAmmo);

        isReloading = false;
    }
    
    private void StartReloadCoroutine() => reloadCoroutine = StartCoroutine(OnReload());

    private void CancelReload()
    {
        isReloading = false;
        StopCoroutine(reloadCoroutine);
    }

    private void View()
    {
        
    }

    private void Aim()
    {
        
    }
}