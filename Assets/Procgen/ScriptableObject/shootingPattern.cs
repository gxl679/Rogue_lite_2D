using UnityEngine;

public abstract class shootingPattern : ScriptableObject
{
    public abstract void Fire(GameObject bulletPrefab, Transform bulletmuzzle,float bulletspeed);
}
