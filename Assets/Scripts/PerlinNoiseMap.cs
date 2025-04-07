using System;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

public class PerlinNoiseMap : MonoBehaviour
{
    public static PerlinNoiseMap Instance { get; private set; } // Singleton instance of the class
    public int width = 18; // Width of the noise map
    public int height = 1000; // Height of the noise map
    [SerializeField] private Tilemap backgroundTilemap; // Reference to the Tilemap component
    [SerializeField] private Tilemap stoneTilemap; // Reference to the Tilemap component
    [SerializeField] private Tilemap oreTilemap; // Reference to the Tilemap component for ore
    [SerializeField] private TileBase backgroundTile; // Tile to use for the background
    [SerializeField] private TileBase stoneTile; // Tile to use for the foreground
    [SerializeField] private int caveEntranceTop = 10; // Height of the cave entrance
    [SerializeField] private int caveEntranceBottom = 4; // Height of the cave entrance
    [SerializeField, Range(0, 1)] private float modifier = 0.4f; // Modifier for the Perlin noise function

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this; // Set the singleton instance
        }
        else
        {
            Destroy(gameObject); // Destroy duplicate instances
        }
    }

    public void Init()
    {
        GenerateBackgroundLayer();
        GenerateCaveEntrance();
        GenerateNoiseMap();

        FillStoneTile(0, -width / 2, width / 2);
    }

    private void GenerateNoiseMap()
    {
        var seed = Random.Range(-10000, 100000);
        var map = new int[width][];
        for (var index = 0; index < width; index++)
        {
            map[index] = new int[height];
        }

        for (var x = 0; x < width; x++)
        {
            for (var y = 0; y < height; y++)
            {
                var sample = Mathf.PerlinNoise(x * modifier + seed, y * modifier + seed);
                map[x][y] = Mathf.RoundToInt(sample * 1.2f ) == 1 ? 2 : 1;
            }
        }

        var halfWidth = width / 2;
        var landingRow = caveEntranceBottom - 3;

        for (var y = 0; y < height; y++)
        {
            var row = -y + caveEntranceBottom;
            FillStoneTile(row, -halfWidth, -halfWidth + 3);
            FillStoneTile(row, halfWidth - 3, halfWidth);

            if (row >= landingRow - 1) // Don't generate the top 2 rows, so the player has a landing spot
            {
                continue;
            }

            for (var x = 2; x < width - 2; x++)
            {
                if (map[x][y] == 2)
                {
                    stoneTilemap.SetTile(new Vector3Int(x - halfWidth, row, 0), stoneTile);
                }
            }
        }

        // Create landing spot for the player
        FillStoneTile(landingRow, -2, 2);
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