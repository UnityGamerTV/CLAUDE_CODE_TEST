using UnityEngine;
using UnityEngine.Tilemaps;

public class TileChunk : MonoBehaviour
{
    [SerializeField] private Tilemap _tilemap;
    [SerializeField] private float _tile1Threshold = 0.85f;
    [SerializeField] private float _tile2Threshold = 0.95f;

    public void Init(Vector2Int coord, int size, TileBase t1, TileBase t2, TileBase t3)
    {
        transform.position = new Vector3(coord.x * size, coord.y * size, 0f);
        _tilemap.ClearAllTiles();

        Random.State saved = Random.state;
        Random.InitState(coord.x * 73856093 ^ coord.y * 19349663);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                _tilemap.SetTile(new Vector3Int(x, y, 0), PickTile(t1, t2, t3));
            }
        }

        Random.state = saved;
    }

    private TileBase PickTile(TileBase t1, TileBase t2, TileBase t3)
    {
        float r = Random.value;
        if (r < _tile1Threshold) return t1;
        if (r < _tile2Threshold) return t2;
        return t3;
    }
}
