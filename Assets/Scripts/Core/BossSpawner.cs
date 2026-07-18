using UnityEngine;

public class BossSpawner : Singleton<BossSpawner>
{
    [SerializeField] private GameObject _bossPrefab;
    [SerializeField] private Camera     _cam;
    [SerializeField] private float      _bossSpawnTime = 120f;
    [SerializeField] private float      _spawnOffset   = 1f;

    private bool _spawned;

    public bool IsSpawned => _spawned;

    private void Update()
    {
        if (_spawned) return;
        if (GameManager.Instance.State != GameState.Playing) return;
        if (GameManager.Instance.ElapsedTime < _bossSpawnTime) return;

        SpawnBoss();
    }

    public void ForceSpawn()
    {
        if (_spawned) return;
        SpawnBoss();
    }

    private void SpawnBoss()
    {
        _spawned = true;
        var bossGo = Instantiate(_bossPrefab, GetSpawnPosition(), Quaternion.identity);
        GameManager.Instance.NotifyBossSpawned(bossGo.GetComponent<IDamageable>());
    }

    private Vector2 GetSpawnPosition()
    {
        float   h   = _cam.orthographicSize;
        Vector2 cam = _cam.transform.position;
        return new Vector2(cam.x, cam.y + h + _spawnOffset);
    }
}
