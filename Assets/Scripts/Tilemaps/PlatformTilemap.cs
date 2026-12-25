using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

// Tiles painted on this tilemap are only solid from above: jump up through them, crouch and jump to drop down.
// Every row of tiles becomes its own platform, so dropping through one does not open the others
[RequireComponent(typeof(Tilemap))]
public class PlatformTilemap : MonoBehaviour
{
    [SerializeField] private float surfaceArc = 160;

    private Tilemap tilemap;

    private void Awake()
    {
        tilemap = GetComponent<Tilemap>();
        BoundsInt bounds = tilemap.cellBounds;

        for (int y = bounds.yMin; y < bounds.yMax; y++)
        {
            for (int x = bounds.xMin; x < bounds.xMax; x++)
            {
                if (!tilemap.HasTile(new Vector3Int(x, y, 0)))
                    continue;

                int firstX = x;

                while (tilemap.HasTile(new Vector3Int(x + 1, y, 0)))
                    x++;

                CreatePlatform(firstX, x, y);
            }
        }
    }

    private void CreatePlatform(int _firstX, int _lastX, int _y)
    {
        Vector3Int firstCell = new Vector3Int(_firstX, _y, 0);
        float height = tilemap.GetCellCenterWorld(firstCell).y + SurfaceOf(tilemap.GetSprite(firstCell));
        float left = tilemap.CellToWorld(firstCell).x;
        float right = tilemap.CellToWorld(new Vector3Int(_lastX + 1, _y, 0)).x;

        GameObject platform = new GameObject("Platform");
        platform.layer = gameObject.layer;
        platform.transform.SetParent(transform);
        platform.transform.position = new Vector3(left, height);

        EdgeCollider2D surface = platform.AddComponent<EdgeCollider2D>();
        surface.SetPoints(new List<Vector2> { Vector2.zero, new Vector2(right - left, 0) });
        surface.usedByEffector = true;

        PlatformEffector2D effector = platform.AddComponent<PlatformEffector2D>();
        effector.useOneWay = true;
        effector.surfaceArc = surfaceArc;
    }

    // How far above the middle of its cell the walkable top of the tile is
    private static float SurfaceOf(Sprite _sprite)
    {
        List<Vector2> shape = new List<Vector2>();

        if (_sprite.GetPhysicsShapeCount() == 0)
            return _sprite.bounds.max.y;

        _sprite.GetPhysicsShape(0, shape);
        float top = float.MinValue;

        foreach (Vector2 point in shape)
            top = Mathf.Max(top, point.y);

        return top;
    }
}
