using UnityEngine;

public class sortingSprite : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField]private int frontSortingOrder=2;
    [SerializeField]private int backSortingOrder=0;
    [SerializeField]private float rotationThreshold;
    private weaponsRotation weaponsRotation;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        weaponsRotation=GetComponent<weaponsRotation>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void adjustSortingOrder()
    {
        float rotationZ=transform.rotation.eulerAngles.z;
        if (rotationZ > 180.0f)
        {
            rotationZ -= 360.0f;
        }
        if (rotationZ > rotationThreshold)
        {
            sprite.sortingOrder=frontSortingOrder;
        }
        else
        {
            sprite.sortingOrder=backSortingOrder;
        }
    }
}
