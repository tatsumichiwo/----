using UnityEngine;

public class GridManager : MonoBehaviour
{
    public int width = 10;
    public int height = 10;
    public float tileWidth = 1.0f;
    public float tileHeight = 0.5f;
    public GameObject tilePrefab;

    private TileData[,] grid;

    void Start()
    {
        grid = new TileData[width, height];
        GenerateGrid();
    }

    void GenerateGrid()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 pos = GridToWorld(x, y);
                GameObject tile = Instantiate(tilePrefab, pos, Quaternion.identity, transform);
                tile.name = $"Tile_{x}_{y}";
                grid[x, y] = new TileData();
            }
        }
    }

    public Vector3 GridToWorld(int x, int y)
    {
        float worldX = (x - y) * tileWidth / 2f;
        float worldY = (x + y) * tileHeight / 2f;
        return new Vector3(worldX, worldY, 0);
    }

    public TileData GetTileData(int x, int y)
    {
        if (x >= 0 && x < width && y >= 0 && y < height)
            return grid[x, y];
        return null;
    }
}

[System.Serializable]
public class TileData
{
    public bool hasMaterial = false;
    public int workerCount = 0;
}