using UnityEngine;
using UnityEngine.Tilemaps;

public class PerlinNoiseMap : MonoBehaviour
{
    public int width = 16; // Width of the noise map
    public int height = 256; // Height of the noise map
    [SerializeField] private Tilemap tilemap; // Reference to the Tilemap component
    [SerializeField] private Tile backgroundTile; // Tile to use for the background
    [SerializeField] private Tile stoneTile; // Tile to use for the foreground

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        // Generate the noise map
        GenerateNoiseMap();
    }

    private void GenerateNoiseMap()
    {

    }
}
