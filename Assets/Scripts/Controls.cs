using UnityEngine;

public class Controls
{
    private float last;
    public bool IsSpamming(float fireRate) => Time.time - last < fireRate;
    public void Update() => last = Time.time;
}