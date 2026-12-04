using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Tilemaps;

public class BoardManager : MonoBehaviour
{
    public class CellData
    {
        public bool Passable;
        public CellObject ContainedObject;
    }

    private CellData[,] m_BoardData;

    private Tilemap m_Tilemap;
    List<Vector2Int> m_EmptyCellsList;

    public int Width;
    public int Height;
    public Tile[] GroundTiles;
    public Tile[] WallTiles;

    public PlayerController Player;

    public FoodObject FoodPrefab;
    public WallObject WallPrefab;
    public TrapObject TrapPrefab;
    public ExitCellObject ExitCellPrefab;
    public Enemy EnemyPrefab;

    public Algorithms algorithm = Algorithms.Empty;

    public enum Algorithms
    {
        Empty,
        RandomWalk,
        SpelunkyStyle
    };

    // Start is called before the first frame update
    public void Init()
    {
        m_Tilemap = GetComponentInChildren<Tilemap>();

        m_BoardData = new CellData[Width, Height];
        m_EmptyCellsList = new List<Vector2Int>();

        switch (algorithm)
        {
            case Algorithms.Empty:
                EmptyMap();
                break;
            case Algorithms.RandomWalk:
                RandomWalkWalls();
                break;
            case Algorithms.SpelunkyStyle:
                SpelunkyLikeWalls();
                break;
        }
        m_EmptyCellsList.Remove(new Vector2Int(1, 1));
        Vector2Int endCoord = new Vector2Int(Width - 2, Height - 2);
        AddObject(Instantiate(ExitCellPrefab), endCoord);
        m_EmptyCellsList.Remove(endCoord);
        GenerateWall();
        GenerateFood();
        GenerateTrap();
        GenerateEnemy();
    }

    public void Clean()
    {
        //no board data, so exit early, nothing to clean
        if (m_BoardData == null)
            return;


        for (int y = 0; y < Height; ++y)
        {
            for (int x = 0; x < Width; ++x)
            {
                var cellData = m_BoardData[x, y];

                if (cellData.ContainedObject != null)
                {
                    //CAREFUL! Destroy the GameObject NOT just cellData.ContainedObject
                    //Otherwise what you are destroying is the JUST CellObject COMPONENT
                    //and not the whole gameobject with sprite
                    Destroy(cellData.ContainedObject.gameObject);
                }

                SetCellTile(new Vector2Int(x, y), null);
            }
        }
    }

    #region MapGenerationMethods
    // This is the default map generation from the tutorial, I just extracted the tile selection in SetWall/SetGround to make it easier to reuse
    void EmptyMap()
    {
        for (int y = 0; y < Height; ++y)
        {
            for (int x = 0; x < Width; ++x)
            {
                m_BoardData[x, y] = new CellData();

                if (x == 0 || y == 0 || x == Width - 1 || y == Height - 1)
                {
                    SetWall(x, y);
                }
                else
                {
                    SetGround(x, y);
                }
            }
        }
    }

    //creates walls by making a constrained walk in the level (throw a 5 sided dice: 1-2 go left, 3-4 go right, 5 go up)
    void SpelunkyLikeWalls()
    {

        //the agent starts at (1,1)
        int agentX = 1;
        int agentY = 1;
        //in this list we save the visited nodes in the path
        List<Vector2Int> path = new List<Vector2Int>();
        //The CarveHole function "makes a hole" (meant as a ground tile) in the specified position and saves it in the path list
        CarveHole(agentX, agentY, ref path);

        /*
         * IMPLEMENT SPELUNKY-LIKE PATH CONSTRUCTION HERE
         */
        while (agentX != Width - 2 || agentY != Height - 2)
        {
            int d5 = Random.Range(1, 6);
            if (d5 == 1 || d5 == 2)
            {
                //move left
                if (agentX > 1)
                    agentX--;
            }
            else if (d5 == 3 || d5 == 4)
            {
                //move right
                if (agentX < Width - 2)
                    agentX++;
            }
            else if (d5 == 5)
            {
                //move up
                if (agentY < Height - 2)
                    agentY++;
            }
            CarveHole(agentX, agentY, ref path);
        }


        //Finally we fill all positions not part of path with walls
        CarveEntirePath(path);
    }

    //creates a path by randomly moving through the level
    void RandomWalkWalls()
    {
        //the agent starts at (1,1)
        int agentX = 1;
        int agentY = 1;
        //in this list we save the visited nodes in the path
        List<Vector2Int> path = new List<Vector2Int>();
        //The CarveHole function "makes a hole" (meant as a ground tile) in the specified position and saves it in the path list
        CarveHole(agentX, agentY, ref path);

        /*
         * IMPLEMENT RANDOM WALK HERE
         */
        while (!(agentX == Width - 2 && agentY == Height - 2))
        {
            int d4 = Random.Range(0, 4); //0-3
            switch (d4)
            {
                case 0:
                    //up
                    if (agentY < Height - 2)
                        agentY++;
                    break;
                case 1:
                    //down
                    if (agentY > 1)
                        agentY--;
                    break;
                case 2:
                    //left
                    if (agentX > 1)
                        agentX--;
                    break;
                case 3:
                    //right
                    if (agentX < Width - 2)
                        agentX++;
                    break;
            }
            CarveHole(agentX, agentY, ref path);
        }

        //Finally we fill all positions not part of path with walls
        CarveEntirePath(path);
    }

    //this function checks if the position we're visiting has already been carved (is already in path)
    //if not, it adds it to the path
    void CarveHole(int x, int y, ref List<Vector2Int> path)
    {
        Vector2Int newPosition = new Vector2Int(x, y);
        if (!path.Contains(newPosition))
            path.Add(newPosition);
    }

    //this function fills the level by adding a random inner wall tile in every tile that is not in the calculated path
    void CarveEntirePath(List<Vector2Int> path)
    {
        //Fill in the level
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                m_BoardData[x, y] = new CellData();
                Vector2Int currentPosition = new Vector2Int(x, y);
                if (!path.Contains(currentPosition) ||
                (x == 0 || y == 0 || x == Width - 1 || y == Height - 1))
                {
                    SetWall(x, y);
                }
                else
                {
                    SetGround(x, y);
                }

            }
        }
    }
    #endregion
    public Vector3 CellToWorld(Vector2Int cellIndex)
    {
        return m_Tilemap.GetCellCenterWorld((Vector3Int)cellIndex);
    }

    public CellData GetCellData(Vector2Int cellIndex)
    {
        if (cellIndex.x < 0 || cellIndex.x >= Width || cellIndex.y < 0 || cellIndex.y >= Height)
        {
            return null;
        }

        return m_BoardData[cellIndex.x, cellIndex.y];
    }

    void GenerateFood()
    {
        GenerateCellObject(FoodPrefab, 5, 6);
    }

    void GenerateWall()
    {
        GenerateCellObject(WallPrefab, 6, 10);
    }

    void GenerateTrap()
    {
        GenerateCellObject(TrapPrefab, 1, 3);
    }

    void GenerateEnemy()
    {
        GenerateCellObject(EnemyPrefab, 1, 3);
    }

    /// <summary>
    /// I decided to consolidate the object generation code, since it was pretty much repeated between walls and food, and then we can use it for other objects as well.
    /// </summary>
    /// <param name="cellObject">The prefab object to spawn</param>
    /// <param name="min">min amount of objects (inclusive)</param>
    /// <param name="max">max amount of objects (exclusive)</param>
    void GenerateCellObject(CellObject cellObject, int min, int max)
    {
        int cellObjectCount = Random.Range(min, max);
        for (int i = 0; i < cellObjectCount; ++i)
        {
            int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int coord = m_EmptyCellsList[randomIndex];

            m_EmptyCellsList.RemoveAt(randomIndex);
            CellObject newCellObject = Instantiate(cellObject);

            AddObject(newCellObject, coord);
        }
    }

    void AddObject(CellObject obj, Vector2Int coord)
    {
        CellData data = m_BoardData[coord.x, coord.y];
        obj.transform.position = CellToWorld(coord);
        data.ContainedObject = obj;
        obj.Init(coord);
    }

    public void SetCellTile(Vector2Int cellIndex, Tile tile)
    {
        m_Tilemap.SetTile(new Vector3Int(cellIndex.x, cellIndex.y, 0), tile);
    }

    public Tile GetCellTile(Vector2Int cellIndex)
    {
        return m_Tilemap.GetTile<Tile>(new Vector3Int(cellIndex.x, cellIndex.y, 0));
    }

    // I got annoyed about writing the Tile selection and updating the BoardData manually, so I decided to encapsulate it in a general SetTile function + added some shortcuts to set ground and wall tiles based on it

    /// <summary>
    /// Quick shortcut to set a random wall tile at (x,y), also updates the BoardData
    /// </summary>
    void SetWall(int x, int y)
    {
        SetTile(x, y, WallTiles, false);
    }

    /// <summary>
    /// Quick shortcut to set a random ground tile at (x,y), also updates the BoardData
    /// </summary>
    void SetGround(int x, int y)
    {
        SetTile(x, y, GroundTiles, true);
    }

    /// <summary>
    /// Selects a sprite tile, adds it to the Tilemap and updates data in the BoardData
    /// </summary>
    void SetTile(int x, int y, Tile[] potentialTiles, bool passable)
    {
        Tile tile = potentialTiles[Random.Range(0, potentialTiles.Length)];
        m_BoardData[x, y].Passable = passable;
        m_Tilemap.SetTile(new Vector3Int(x, y, 0), tile);
        if (passable)
        {
            m_EmptyCellsList.Add(new Vector2Int(x, y));
        }
    }
}
