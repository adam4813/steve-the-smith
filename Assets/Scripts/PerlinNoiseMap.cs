using System.Collections.Generic;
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
    [SerializeField, Range(0, 1)] private float stoneModifier = 0.4f; // Modifier for the Perlin noise function
    [SerializeField, Range(0, 1)] private float oreModifier = 0.4f; // Modifier for the Perlin noise function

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
        ClearTilemaps();

        GenerateBackgroundLayer();
        GenerateCaveEntrance();
        GenerateStoneLayer();
        GenerateOreLayer();

        stoneTilemap.gameObject.GetComponent<TilemapCollider2D>().ProcessTilemapChanges();
    }

    private void ClearTilemaps()
    {
        stoneTilemap.ClearAllTiles();
        oreTilemap.ClearAllTiles();
        backgroundTilemap.ClearAllTiles();
    }

    private void GenerateOreLayer()
    {
        var map = GenerateNoiseMap(oreModifier, .65f);
        var halfWidth = width / 2;

        for (var y = 0; y < height - 3; y++)
        {
            var row = -y + caveEntranceBottom;

            for (var x = 3; x < width - 3; x++)
            {
                var position = new Vector3Int(x - halfWidth, row, 0);
                if (map[x][y] != 2 || !stoneTilemap.HasTile(position)) continue;

                var availableOres = GameManager.Instance.OresList.FindAll(oreSo => oreSo.requiredMineDepth <= -row);
                if (availableOres.Count == 0)
                {
                    continue; // No ores available for this depth
                }

                var weightedList = new List<OreScriptableObject>();
                foreach (var oreSo in availableOres)
                {
                    for (var i = 0; i < oreSo.spawnChance * 100; i++)
                    {
                        weightedList.Add(oreSo);
                    }
                }

                var randomOre = weightedList[Random.Range(0, weightedList.Count)];
                oreTilemap.SetTile(position, randomOre.tile);
            }
        }
    }

    private void GenerateStoneLayer()
    {
        var map = GenerateNoiseMap(stoneModifier);
        var halfWidth = width / 2;
        var landingRow = caveEntranceBottom - 3;

        for (var y = 0; y < height; y++)
        {
            var row = -y + caveEntranceBottom;
            FillStoneTile(row, -halfWidth, -halfWidth + 3);
            FillStoneTile(row, halfWidth - 3, halfWidth);

            if (row > landingRow) // Don't generate the top few rows, so the player has a landing spot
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
        // Make the bottom solid
        for (var i = -1; i < 5; i++)
        {
            FillStoneTile(-height + caveEntranceBottom - i, -halfWidth, halfWidth);
        }
    }

    private int[][] GenerateNoiseMap(float modifier, float amplifier = 1.2f)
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
                map[x][y] = Mathf.RoundToInt(sample * amplifier) == 1 ? 2 : 1;
            }
        }

        return map;
    }

    private void GenerateBackgroundLayer()
    {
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