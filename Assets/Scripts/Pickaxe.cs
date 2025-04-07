using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Collider2D))]
public class Pickaxe : MonoBehaviour
{
    private const int StoneHardness = 1;
    private const int SideEdge = 8;
    private const int TopEdge = 4;
    [SerializeField] private int maxDepth = 250;
    [SerializeField] private float cooldown = 0.5f;
    [SerializeField] private Tilemap stoneMap;
    [SerializeField] private Tilemap oreMap;
    [SerializeField] private AudioSource pickaxeSound;
    private PlayerMovement playerMovement;
    private readonly Dictionary<TileBase, OreScriptableObject> tileToOreMap = new();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        playerMovement = GetComponentInParent<PlayerMovement>();
        GameManager.Instance.OresList.ForEach(ore => { tileToOreMap[ore.tile] = ore; });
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
        //tilePosition.x += playerMovement.IsFacingRight() ? 1 : -1;
        tilePosition.y += 1;
        return tilePosition;
    }

    private Vector3Int GetDownTilePosition()
    {
        var tilePosition = stoneMap.WorldToCell(playerMovement.gameObject.transform.position);
        //tilePosition.x += playerMovement.IsFacingRight() ? 1 : -1;
        tilePosition.y -= 1;
        return tilePosition;
    }

    private TileBase GetTargetTile(Vector3Int tilePosition)
    {
        if (tilePosition.x is >= SideEdge or < -SideEdge || tilePosition.y >= TopEdge || tilePosition.y < -maxDepth)
        {
            return null;
        }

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

        if (StoneHardness > GameManager.Instance.GetDurability())
        {
            Debug.Log("Pickaxe broke!");
            return;
        }

        var tile = GetTargetTile(tilePosition);
        if (!tile) return;

        var durabilityRequired = StoneHardness;

        if (tileToOreMap.TryGetValue(tile, out var oreScriptableObject))
        {
            if (oreScriptableObject.hardness > GameManager.Instance.GetDurability())
            {
                Debug.Log("Pickaxe broke!");
                return;
            }

            GameManager.Instance.AddOre(oreScriptableObject, 1);
            oreMap.SetTile(tilePosition, null);

            durabilityRequired = oreScriptableObject.hardness;
        }

        GameManager.Instance.SetDurability(GameManager.Instance.GetDurability() - durabilityRequired);
        stoneMap.SetTile(tilePosition, null);

        pickaxeSound.Play();
    }
}