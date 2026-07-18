using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class EnemySpawner : Singleton<EnemySpawner>
{
    [SerializeField] private EnemyController _enemyPrefab;
    [SerializeField] private SpawnerData     _spawnerData;
    [SerializeField] private Camera          _cam;

    private ObjectPool<EnemyController>    _pool;
    private readonly List<EnemyController> _activeEnemies = new();
    private Transform   _playerTransform;
    private IDamageable _player;
    private float       _spawnTimer;

    protected override void Awake()
    {
        base.Awake();
        _pool = new ObjectPool<EnemyController>(
            createFunc:      () => Instantiate(_enemyPrefab, transform),
            actionOnGet:     e  => e.gameObject.SetActive(true),
            actionOnRelease: e  => e.gameObject.SetActive(false),
            actionOnDestroy: e  => Destroy(e.gameObject),
            defaultCapacity: 20,
            maxSize:         50
        );
    }

    private void Start()
    {
        var playerGo = GameObject.FindWithTag(Tags.Player);
        if (playerGo != null)
        {
            _playerTransform = playerGo.transform;
            _player          = playerGo.GetComponent<IDamageable>();
        }
    }

    private void Update()
    {
        if (GameManager.Instance.State != GameState.Playing) return;

        SpawnerData.WaveConfig wave = GetCurrentWave(GameManager.Instance.ElapsedTime);

        _spawnTimer -= Time.deltaTime;
        if (_spawnTimer <= 0f && _activeEnemies.Count < wave.MaxCount)
        {
            SpawnEnemy();
            _spawnTimer = wave.Interval;
        }
    }

    private void LateUpdate()
    {
        if (_playerTransform == null) return;

        for (int i = _activeEnemies.Count - 1; i >= 0; i--)
        {
            if (Vector2.Distance(_activeEnemies[i].transform.position, _playerTransform.position) > _spawnerData.DespawnDistance)
                Return(_activeEnemies[i]);
        }
    }

    public int WaveCount => _spawnerData != null ? _spawnerData.Waves.Length : 0;

    public void SpawnFromWave(int waveIndex, int count)
    {
        if (_playerTransform == null) return;
        var wave = _spawnerData.Waves[waveIndex];
        for (int i = 0; i < count; i++)
        {
            var data          = wave.EnemyPool[Random.Range(0, wave.EnemyPool.Length)];
            EnemyController enemy = _pool.Get();
            enemy.transform.position = GetSpawnPosition();
            enemy.Init(data, _playerTransform, _player);
            _activeEnemies.Add(enemy);
        }
    }

    public void Return(EnemyController enemy)
    {
        _activeEnemies.Remove(enemy);
        _pool.Release(enemy);
    }

    public EnemyController SpawnAt(EnemyData data, Vector2 position)
    {
        EnemyController enemy = _pool.Get();
        enemy.transform.position = position;
        enemy.Init(data, _playerTransform, _player);
        _activeEnemies.Add(enemy);
        return enemy;
    }

    private void SpawnEnemy()
    {
        var pool  = GetCurrentWave(GameManager.Instance.ElapsedTime).EnemyPool;
        var data  = pool[Random.Range(0, pool.Length)];
        EnemyController enemy = _pool.Get();
        enemy.transform.position = GetSpawnPosition();
        enemy.Init(data, _playerTransform, _player);
        _activeEnemies.Add(enemy);
    }

    private Vector2 GetSpawnPosition()
    {
        float h      = _cam.orthographicSize;
        float w      = h * _cam.aspect;
        Vector2 cam  = _cam.transform.position;
        float offset = _spawnerData.SpawnEdgeOffset;

        int edge = Random.Range(0, 4);
        return edge switch
        {
            0 => new Vector2(Random.Range(cam.x - w, cam.x + w), cam.y + h + offset),
            1 => new Vector2(Random.Range(cam.x - w, cam.x + w), cam.y - h - offset),
            2 => new Vector2(cam.x - w - offset, Random.Range(cam.y - h, cam.y + h)),
            _ => new Vector2(cam.x + w + offset, Random.Range(cam.y - h, cam.y + h)),
        };
    }

    private SpawnerData.WaveConfig GetCurrentWave(float elapsed)
    {
        var waves = _spawnerData.Waves;
        for (int i = waves.Length - 1; i >= 0; i--)
            if (elapsed >= waves[i].StartTime) return waves[i];
        return waves[0];
    }
}
