using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;
using Cinemachine;

public class playerHandler : MonoBehaviour
{
    [SerializeField] private Walker walker;
    [SerializeField] private Tilemap groundTilemap;
    [SerializeField] private GameObject playerprefab;
    [SerializeField] private CinemachineVirtualCamera virtualCamera;
    private GameObject playerInstance;
    void Start()
    {
        StartCoroutine(PlacePlayerAferGenerate());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private Vector2Int? GetLeftMostFloorPosition()
    {
        Vector2Int? leftmost=null;
        for(int x=walker.GetGridMin().x;x<=walker.GetGridMax().x;x++)
        {
            for(int y=walker.GetGridMin().y;y<=walker.GetGridMax().y;y++)
            {
                Vector3Int tilePos=new Vector3Int(x,y,0);
                if(groundTilemap.HasTile(tilePos))
                {
                    Vector2Int pos=new Vector2Int(x,y);
                    if(!leftmost.HasValue || pos.x<leftmost.Value.x||( pos.x==leftmost.Value.x && pos.y<leftmost.Value.y))
                    {
                        leftmost=pos;
                    }
                }
            }
            
        }
        return leftmost;
    }
    public void RegeneratePlayer(){
        StartCoroutine(PlacePlayerAferGenerate());
    }
    IEnumerator PlacePlayerAferGenerate()
    {
        while(!IsGeneratedComplete())
        {
            yield return null;
        }
        PlacePlayer();
    }
    private bool IsGeneratedComplete()
    {
        for(int x = walker.GetGridMin().x; x < walker.GetGridMax().x; x++)
        {
            for(int y = walker.GetGridMin().y; y < walker.GetGridMax().y; y++)
            {
                if(groundTilemap.HasTile(new Vector3Int(x, y, 0)))
                {
                    return true;
                }
            }
        }
        return false;
    }
    void PlacePlayer()
    {
        if(playerInstance!=null)
        {
            Destroy(playerInstance);
        }
        Vector2Int? leftmostPos=GetLeftMostFloorPosition();
        if(leftmostPos.HasValue)
        {
            Vector3 worldPos=groundTilemap.CellToWorld(new Vector3Int(leftmostPos.Value.x,leftmostPos.Value.y,0));
            worldPos+=new Vector3(0.5f,0.5f,0);
            playerInstance=Instantiate(playerprefab,worldPos,Quaternion.identity);
            if(virtualCamera!=null)
            {
                virtualCamera.Follow=playerInstance.transform;
            } 
        }
    }
}