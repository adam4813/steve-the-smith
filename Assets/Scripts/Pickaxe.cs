using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Collider2D))]
public class Pickaxe : MonoBehaviour
{
    [SerializeField] private float cooldown = 0.5f;
    [SerializeField] private Tilemap stoneMap;
    [SerializeField] private Tilemap oreMap;
    private PlayerMovement playerMovement;
    private readonly Dictionary<TileBase, OreScriptableObject> tileToOreMap = new();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        playerMovement = GetComponentInParent<PlayerMovement>();
        GameManager.Instance.OresList.ForEach(ore =>
        {
            var tile = ore.tile;
            if (tile != null)
            {
                tileToOreMap[tile] = ore;
            }
        });
    }

    private Vector3Int GetHorizontalTilePosition()
    {
        var tilePosition = stoneMap.WorldToCell(playerMovement.gameObject.transform.position);
        tilePosition.x += playerMovement.IsFacingRight() ? 1 : -1;
        return tilePosition;
    }

    private Vector3Int GetUpTilePosition()
    {
        var tilePosition = stoneMap.WorldToCell(playerMovement.gameObject.transform.position);
        tilePosition.x += playerMovement.IsFacingRight() ? 1 : -1;
        tilePosition.y += 1;
        return tilePosition;
    }

    private Vector3Int GetDownTilePosition()
    {
        var tilePosition = stoneMap.WorldToCell(playerMovement.gameObject.transform.position);
        tilePosition.x += playerMovement.IsFacingRight() ? 1 : -1;
        tilePosition.y -= 1;
        return tilePosition;
    }

    private TileBase GetTargetTile(Vector3Int tilePosition)
    {
        return oreMap.GetTile(tilePosition) ?? stoneMap.GetTile(tilePosition);
    }

    private void Update()
    {
        Vector3Int tilePosition;
        if (Input.GetKeyDown(KeyCode.E))
        {
            tilePosition = GetUpTilePosition();
        }
        else if (Input.GetKeyDown(KeyCode.F))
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

        if (tileToOreMap.TryGetValue(tile, out var oreScriptableObject))
        {
            Debug.Log($"Collected {oreScriptableObject.oreName}");
            GameManager.Instance.AddOre(oreScriptableObject, 1);
            oreMap.SetTile(tilePosition, null);
        }

        stoneMap.SetTile(tilePosition, null);
    }
}