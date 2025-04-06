using UnityEngine;
using UnityEngine.Tilemaps;

public class PerlinNoiseMap : MonoBehaviour
{
    public int width = 18; // Width of the noise map
    public int height = 1000; // Height of the noise map
    [SerializeField] private Tilemap backgroundTilemap; // Reference to the Tilemap component
    [SerializeField] private Tilemap stoneTilemap; // Reference to the Tilemap component
    [SerializeField] private Tilemap oreTilemap; // Reference to the Tilemap component for ore
    [SerializeField] private TileBase backgroundTile; // Tile to use for the background
    [SerializeField] private TileBase stoneTile; // Tile to use for the foreground
    [SerializeField] private int caveEntranceTop = 10; // Height of the cave entrance
    [SerializeField] private int caveEntranceBottom = 4; // Height of the cave entrance

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Generate the noise map
        GenerateNoiseMap();
    }

    public void Init()
    {
        GenerateBackgroundLayer();
        GenerateCaveEntrance();

        FillStoneTile(0, -width / 2, width / 2);
    }

    private void GenerateNoiseMap()
    {
    }

    private void GenerateBackgroundLayer()
    {
        backgroundTilemap.ClearAllTiles();

        for (var y = -caveEntranceTop; y < height; y++)
        {
            for (var x = -width / 2; x < width / 2; x++)
            {
                backgroundTilemap.SetTile(new Vector3Int(x, -y, 0), backgroundTile);
            }
        }
    }

    private void FillStoneTile(int row, int columnStart, int columnEnd)
    {
        for (var x = columnStart; x < columnEnd; x++)
        {
            stoneTilemap.SetTile(new Vector3Int(x, row, 0), stoneTile);
        }
    }

    private void GenerateCaveEntrance()
    {
        stoneTilemap.ClearAllTiles();

        var halfWidth = width / 2;

        for (var y = caveEntranceBottom; y <= caveEntranceTop; y++)
        {
            if (y <= caveEntranceBottom + 1)
            {
                FillStoneTile(y, -halfWidth, -1);
            }

            if (y <= caveEntranceBottom + 2)
            {
                FillStoneTile(y, 1, halfWidth);
                continue;
            }

            FillStoneTile(y, -halfWidth, halfWidth);
        }
    }
}