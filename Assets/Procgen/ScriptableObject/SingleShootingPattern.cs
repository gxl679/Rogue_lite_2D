using System;
using UnityEngine;
[CreateAssetMenu(fileName = "SingleShootPattern", menuName = "ShootPatterns/SingleShootPattern")]
public class SingleShootingPattern : shootingPattern
{
    public override void Fire(GameObject bulletPrefab, Transform bulletmuzzle, float bulletspeed)
    {
        GameObject bullet = Instantiate(bulletPrefab, bulletmuzzle.position, bulletmuzzle.rotation);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        rb.linearVelocity = bulletmuzzle.right * bulletspeed;
    }
}
