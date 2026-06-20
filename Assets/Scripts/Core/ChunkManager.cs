using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Tilemaps;

public class ChunkManager : Singleton<ChunkManager>
{
    [SerializeField] private TileChunk _chunkPrefab;
    [SerializeField] private TileBase  _tile1;
    [SerializeField] private TileBase  _tile2;
    [SerializeField] private TileBase  _tile3;
    [SerializeField] private int       _chunkSize  = 16;
    [SerializeField] private int       _viewRadius = 1;
    [SerializeField] private Camera    _cam;

    private ObjectPool<TileChunk>             _pool;
    private readonly Dictionary<Vector2Int, TileChunk> _active = new();
    private readonly List<Vector2Int>         _toRelease = new();

    protected override void Awake()
    {
        base.Awake();
        _pool = new ObjectPool<TileChunk>(
            createFunc:      () => Instantiate(_chunkPrefab, transform),
            actionOnGet:     c  => c.gameObject.SetActive(true),
            actionOnRelease: c  => c.gameObject.SetActive(false),
            actionOnDestroy: c  => Destroy(c.gameObject),
            defaultCapacity: 9,
            maxSize:         25
        );
    }

    private void LateUpdate()
    {
        Vector2Int center = WorldToChunk(_cam.transform.position);
        LoadChunksInView(center);
        ReleaseOutOfViewChunks(center);
    }

    private void LoadChunksInView(Vector2Int center)
    {
        for (int cy = center.y - _viewRadius; cy <= center.y + _viewRadius; cy++)
        {
            for (int cx = center.x - _viewRadius; cx <= center.x + _viewRadius; cx++)
            {
                var coord = new Vector2Int(cx, cy);
                if (_active.ContainsKey(coord)) continue;

                TileChunk chunk = _pool.Get();
                chunk.Init(coord, _chunkSize, _tile1, _tile2, _tile3);
                _active[coord] = chunk;
            }
        }
    }

    private void ReleaseOutOfViewChunks(Vector2Int center)
    {
        _toRelease.Clear();
        foreach (var coord in _active.Keys)
        {
            if (Mathf.Abs(coord.x - center.x) > _viewRadius ||
                Mathf.Abs(coord.y - center.y) > _viewRadius)
            {
                _toRelease.Add(coord);
            }
        }

        foreach (var coord in _toRelease)
        {
            _pool.Release(_active[coord]);
            _active.Remove(coord);
        }
    }

    private Vector2Int WorldToChunk(Vector3 worldPos)
    {
        return new Vector2Int(
            Mathf.FloorToInt(worldPos.x / _chunkSize),
            Mathf.FloorToInt(worldPos.y / _chunkSize)
        );
    }
}
