
using UnityEngine;
using UnityEngine.Tilemaps;

public class GridManager : MonoBehaviour
{
    public static GridManager instance;

    [Header("Tilemap 종류")]
    public Tilemap backgroundTilemap;
    public Tilemap wallTilemap;
    public Tilemap objectTilemap;

    void Awake()
    {
        instance = this;
    }

    // 이동 가능 여부 검사
    public bool IsWall(Vector2 position)
    {
        Vector3Int cellPos = new Vector3Int(
            Mathf.RoundToInt(position.x),
            Mathf.RoundToInt(position.y),
            0
        );

        // 벽
        if (wallTilemap.HasTile(cellPos))
            return true;

        // 상호작용 가능한 물건
        if (objectTilemap.HasTile(cellPos))
            return true;

        return false;
    }
}
