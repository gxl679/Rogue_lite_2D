using UnityEngine;

public class AmmoCollect : MonoBehaviour
{
    [SerializeField] private int ammoAmount = 10;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Ammunition.AmmoCount += ammoAmount;
            Destroy(gameObject);
        }
    }
}
