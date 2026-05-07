using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField]private float lifetime=5f;
    private CircleCollider2D circleCollider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject,lifetime);   
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Solid"))
        {
            Destroy(gameObject);
        }
    }
}
