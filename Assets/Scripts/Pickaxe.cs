using System;
using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Collider2D))]
public class Pickaxe : MonoBehaviour
{
    [SerializeField] private float cooldown = 0.5f; // Cooldown time for the pickaxe
    [SerializeField] private Tilemap tilemap; // Reference to the Tilemap component
    private PlayerMovement playerMovement; // Reference to the PlayerMovement component

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        playerMovement = GetComponentInParent<PlayerMovement>();
    }

    private Vector3Int GetHorizontalTilePosition()
    {
        var tilePosition = tilemap.WorldToCell(playerMovement.gameObject.transform.position);
        tilePosition.x += playerMovement.IsFacingRight() ? 1 : -1;
        return tilePosition;
    }

    private Vector3Int GetDownTilePosition()
    {
        var tilePosition = tilemap.WorldToCell(playerMovement.gameObject.transform.position);
        tilePosition.x += playerMovement.IsFacingRight() ? 1 : -1;
        tilePosition.y -= 1;
        return tilePosition;
    }

    private TileBase GetTargetTile(Vector3Int tilePosition)
    {
        return tilemap.GetTile(tilePosition);
    }

    private void Update()
    {
        Vector3Int tilePosition;
        if (Input.GetKeyDown(KeyCode.E))
        {
            tilePosition = GetHorizontalTilePosition();
        }
        else if (Input.GetKeyDown(KeyCode.C))
        {
            tilePosition = GetDownTilePosition();
        }
        else
        {
            return;
        }

        var tile = GetTargetTile(tilePosition);
        if (!tile) return;

        tilemap.SetTile(tilePosition, null);
    }
}