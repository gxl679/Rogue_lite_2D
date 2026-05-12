using UnityEngine;

[CreateAssetMenu(fileName = "TripleShotPattern", menuName = "ShootingPatterns/TripleShotPattern")]
public class TripleShotPattern : shootingPattern
{
    [SerializeField]private float spreadAngle=15f;
    public override void Fire(GameObject bulletPrefab, Transform bulletmuzzle, float bulletspeed)
    {
        for(int i=0;i<3;i++)
        {
            
            Quaternion spreadRotation = bulletmuzzle.rotation * Quaternion.Euler(0, 0, i*spreadAngle);
            GameObject bullet = Instantiate(bulletPrefab, bulletmuzzle.position, spreadRotation);
            Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
            if(rb!=null)
            {
                rb.linearVelocity = spreadRotation  * Vector2.right * bulletspeed;
            }
             
        }
    }
    
}
