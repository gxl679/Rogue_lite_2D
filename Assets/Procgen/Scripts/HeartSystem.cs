using UnityEngine;
using UnityEngine.UI;
public class HeartSystem : MonoBehaviour
{
    [SerializeField] private const int HEART_ROW_SIZE=8;
    [SerializeField] private const int HEART_OFFSET=96;
    [SerializeField]private Sprite[] heartsprites;
    [SerializeField] private GameObject heartPrefab;
    [SerializeField] private RectTransform heartContainer;
    private float lastHealth=-1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitializeHearts();
    }

    // Update is called once per frame
    void Update()
    {
        if(PlayerHealth.Health!=lastHealth)
        {
            UpdateHearts();
            lastHealth=PlayerHealth.Health;
        }
    }
    void InitializeHearts()
    {
        foreach(Transform child in heartContainer)
        {
            Destroy(child.gameObject);
        }
        //
        int maxHearts=Mathf.Min(Mathf.CeilToInt(PlayerHealth.Health),PlayerHealth.clampedHealth);
        //
        for(int i=0;i<maxHearts;i++)
        {
            GameObject newheart=Instantiate(heartPrefab,heartContainer);
            RectTransform heartRect=newheart.GetComponent<RectTransform>();
            int x=(i%HEART_ROW_SIZE)*HEART_OFFSET;
            int y=-(i/HEART_ROW_SIZE)*HEART_OFFSET;
            heartRect.anchoredPosition=new Vector2(x,y);
        }
        UpdateHearts();
    }
    void UpdateHearts()
    {
        int index=0;
        float currentHealth=PlayerHealth.Health;
        int lastFullHeart=Mathf.FloorToInt(currentHealth);
        foreach(Transform heart in heartContainer)
        {
            Image heartImage=heart.GetComponent<Image>();
            if(index>lastFullHeart)
            {//满血
                heartImage.sprite=heartsprites[0];
            }
            else if(index==lastFullHeart)
            {//失去四分之一血量
                // heartImage.sprite=heartsprites[Mathf.RoundToInt((currentHealth%1)*2)+1];
                float fractionalHealth=currentHealth-lastFullHeart;
                int frame=Mathf.FloorToInt(fractionalHealth*4);
                heartImage.sprite=heartsprites[frame];
            }
            else
            {//满血
                heartImage.sprite=heartsprites[heartsprites.Length-1];
            }
            index++;
        }
    }
}
