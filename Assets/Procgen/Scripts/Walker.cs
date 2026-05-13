using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
public class Walker : MonoBehaviour
{
    [Header("tilemap Renferences")]
    [SerializeField] private Tilemap GroundTilemap;
    [SerializeField] private Tilemap BackGroundTileMap;
    [Header("tile References")]
    [SerializeField] private TileBase floorTile;
    [SerializeField] private TileBase backgroundTile;
    [Header("Generation Parameters")]
    [SerializeField] private int Maxiterations=100;//最大迭代次数
    [SerializeField] private int WalkerCounts=1;
    [SerializeField] private int boardSize=3;
    [SerializeField][Range(0f,1f)]private float directionChangeChance=1f;
    [SerializeField]private Vector2Int startPosOffset=new Vector2Int(0,0);
    [SerializeField] private Vector2Int customGridSize=new Vector2Int(20,20);
    [SerializeField] private playerHandler playerHandel;
    [SerializeField] private ObjectPlacer objectPlacer;
    //网格和walker管理变量
    private bool [,] visitedGrid;
    private Vector2Int gridSize;
    private Vector2Int gridMin;
    private Vector2Int gridMax;
    private Vector2Int walkerMin;
    private Vector2Int walkerMax;
    private PlayerInput playerInput;
    void Awake()
    {
        playerInput=GetComponent<PlayerInput>();

    }
    public void OnRestart(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            CaculateGridBounds();
            GenerateLevel();
            if(playerHandel!=null)
            {
                playerHandel.RegeneratePlayer();
            }
        }

    }
    void Start()
    {
        CaculateGridBounds();
        GenerateLevel();
    }

    
    void Update()
    {
        
    }
    private void CaculateGridBounds()
    {
        //确保网格足够大以包括边界
        gridSize=new Vector2Int(Mathf.Max(customGridSize.x,boardSize*2+1),Mathf.Max(customGridSize.y,boardSize*2+1));
        //将网格中心对齐到 tilemap 坐标系中的 (0,0) 点
        gridMin=new Vector2Int(-gridSize.x/2, -gridSize.y/2);
        gridMax=new Vector2Int(gridMin.x+gridSize.x+1,gridMin.y+gridSize.y-1);
        //Define walkable area by shrinking the grid by boardSize
        walkerMin=new Vector2Int(gridMin.x+boardSize,gridMin.y+boardSize);
        walkerMax=new Vector2Int(gridMax.x-boardSize,gridMax.y-boardSize);
        //确保walker边界合法,至少1x1
        walkerMin.x=Mathf.Min(walkerMin.x,walkerMax.x);
        walkerMin.y=Mathf.Min(walkerMin.y,walkerMax.y);
        walkerMax.x=Mathf.Max(walkerMax.x,walkerMin.x);
        walkerMax.y=Mathf.Max(walkerMax.y,walkerMin.y);
    }
    void GenerateLevel()
    {
        //Clear both tilemap
        GroundTilemap.ClearAllTiles();  
        BackGroundTileMap.ClearAllTiles();
        //Initialize visited grid
        visitedGrid=new bool[gridSize.x,gridSize.y];
        //计算walker初始位置(walkable area center + offset)
        Vector2Int startPos=new Vector2Int((walkerMin.x+walkerMax.x)/2,(walkerMin.y+walkerMax.y)/2)+startPosOffset;
        //限制初始位置在walker边界内
        startPos.x=Mathf.Clamp(startPos.x,walkerMin.x,walkerMax.x);
        startPos.y=Mathf.Clamp(startPos.y,walkerMin.y,walkerMax.y);

        for (int i = 0; i < WalkerCounts; i++)
        {
            RandomWlaker(startPos);
        }

        FillTilemaps();
        //触发物体放置脚本在关卡生成后
        if(objectPlacer!=null)
        {
            objectPlacer.OnLevelGenerated();
        }

    }
    //根据已访问的瓦片数组来填充瓦片地图
    void FillTilemaps()
    {
        for(int x = 0;x < gridSize.x; x++)
        {
            for(int y = 0; y < gridSize.y; y++)
            {
                //数组索引映射到网格地图坐标系
                Vector3Int tilePos=new Vector3Int(x+gridMin.x,y+gridMin.y,0);
                if (visitedGrid[x, y])
                {
                    //放置floor tile在groundtile
                    GroundTilemap.SetTile(tilePos,floorTile);
                }
                else
                {
                    //放置background tile在background tilemap
                    BackGroundTileMap.SetTile(tilePos,backgroundTile);
                }
            }
        }
    }
    private void RandomWlaker(Vector2Int startPos)
    {
        Vector2Int currentPos = startPos;
        Vector2Int[] directions = new Vector2Int[]
        {
            // new Vector2Int(0,1),
            // new Vector2Int(0,-1),
            // new Vector2Int(1,0),
            // new Vector2Int(-1,0),        
            Vector2Int.up,     
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right
        };
        Vector2Int currentDirection = directions[Random.Range(0, directions.Length)];
        //标记当前位置为可访问
        if(IsWithinWalkerBounds(currentPos))
        {
            int arryX=currentPos.x-gridMin.x;
            int arryY=currentPos.y-gridMin.y;
            visitedGrid[arryX,arryY]=true;

        }
        // 按最大迭代步数执行行走
        for(int i=0;i<Maxiterations;i++)
        {
            // 随机改变方向
            if (Random.value < directionChangeChance)
            {
                currentDirection = directions[Random.Range(0, directions.Length)];
            }
            //向新方向移动
            currentPos+=currentDirection;
            //限制新位置在可行走边界
            currentPos.x=Mathf.Clamp(currentPos.x,walkerMin.x,walkerMax.x);
            currentPos.y=Mathf.Clamp(currentPos.y,walkerMin.y,walkerMax.y);
            if(IsWithinWalkerBounds(currentPos))
            {
                int arryX=currentPos.x-gridMin.x;
                int arryY=currentPos.y-gridMin.y;
                visitedGrid[arryX,arryY]=true;
            }

        }
    }
    private bool IsWithinWalkerBounds(Vector2Int pos)
    {
        return  pos.x >= walkerMin.x && pos.x <= walkerMax.x && pos.y >= walkerMin.y && pos.y <= walkerMax.y;
    }

    public Vector2Int GetGridMin()=>gridMin;
    public Vector2Int GetGridMax()=>gridMax;
}
