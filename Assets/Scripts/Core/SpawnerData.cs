using System;
using UnityEngine;

[CreateAssetMenu(fileName = "SpawnerData", menuName = "Game/SpawnerData")]
public class SpawnerData : ScriptableObject
{
    [Serializable]
    public struct WaveConfig
    {
        [SerializeField] private float      _startTime;
        [SerializeField] private float      _interval;
        [SerializeField] private int        _maxCount;
        [SerializeField] private EnemyData[] _enemyPool;

        public float       StartTime  => _startTime;
        public float       Interval   => _interval;
        public int         MaxCount   => _maxCount;
        public EnemyData[] EnemyPool  => _enemyPool;
    }

    [SerializeField] private WaveConfig[] _waves;
    [SerializeField] private float        _despawnDistance = 31f;
    [SerializeField] private float        _spawnEdgeOffset = 1f;

    public WaveConfig[] Waves           => _waves;
    public float        DespawnDistance => _despawnDistance;
    public float        SpawnEdgeOffset => _spawnEdgeOffset;
}
