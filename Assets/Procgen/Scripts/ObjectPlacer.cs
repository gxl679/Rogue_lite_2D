using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ObjectPlacer : MonoBehaviour
{
    [SerializeField]private GameObject prefab;
    [SerializeField]private int prefabNumber=10;
    [SerializeField]private Walker walker;
    [SerializeField]private Tilemap groundTilemap;
    private List<GameObject> placedObjects = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    //6
    //触发object placement的公开方法
    public void OnLevelGenerated()
    {
        StartCoroutine(PlaceObjectsAfterGeneration());
    }
    //5
    private IEnumerator PlaceObjectsAfterGeneration()
    {
        //等待直到生成完成
        while(!isGenerationComplete())
        {
            yield return new WaitForSeconds(0.5f);
        }
        //生成完成后放置对象
        PlaceObjects();
    }
    private bool isGenerationComplete()
    {
        //1.检查walker和groundTilemap是否存在
        if(walker==null||groundTilemap==null)
        {
            return false;
        }
        for(int x=walker.GetGridMin().x;x<=walker.GetGridMax().x;x++)
        {
            for(int y=walker.GetGridMin().y;y<=walker.GetGridMax().y;y++)
            {
                if(groundTilemap.HasTile(new Vector3Int(x,y,0)))
                {
                    return true;
                }
            }
        }
        return false;
    }
    //2清除先前放置的对象
    private void ClearPlacedObjects()
    {
        foreach(GameObject obj in placedObjects)
        {
            if(obj!=null)
            {
                Destroy(obj);
            }
        }
        placedObjects.Clear();
    }
    //获取floor tilr 位置从groundtilemap
    private List<Vector3Int> GetFloorPosition()
    {
        List<Vector3Int> floorPositions=new List<Vector3Int>();
        for(int x=walker.GetGridMin().x;x<=walker.GetGridMax().x;x++)
        {
            for(int y=walker.GetGridMin().y;y<=walker.GetGridMax().y;y++)
            {
                Vector3Int tilePos=new Vector3Int(x,y,0);
                if(groundTilemap.HasTile(tilePos))
                {
                    floorPositions.Add(tilePos);
                }
            }
        }
        return floorPositions;
    }
    //s随机放置对象在floor tile上
    private void PlaceObjects()
    {
        ClearPlacedObjects();
        if(prefab==null||walker==null||groundTilemap==null)
        {
            Debug.LogWarning("Prefab,Walker,or GroundTilemap is missing");
            return;
        }
        //获取所有地板瓦片位置
        List<Vector3Int> floorPositions=GetFloorPosition();
        if(floorPositions.Count==0)
        {
            Debug.LogWarning("No floor tiles found for object placement");
            return;
        }
        //随机选择位置放置对象
        int prefabToplace=Mathf.Min(prefabNumber,floorPositions.Count);
        for(int i = 0; i < prefabToplace; i++)
        {
            if(floorPositions.Count==0)
            {
                break;
            }
            int randomIndex=Random.Range(0,floorPositions.Count);
            Vector3Int tilePos=floorPositions[randomIndex];
            //转换地图坐标为世界坐标
            Vector3 worldPos=groundTilemap.CellToWorld(tilePos)+new Vector3(0.5f,0.5f,0);
            //实例化对象
            GameObject obj=Instantiate(prefab,worldPos,Quaternion.identity,transform);
            placedObjects.Add(obj);
            //从列表中移除已使用的位置,避免重叠
            floorPositions.RemoveAt(randomIndex);
        }
        Debug.Log($"Placed {prefabToplace} objects in the level.");
    }
}
