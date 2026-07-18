using UnityEngine;

[CreateAssetMenu(fileName = "BossData", menuName = "Game/BossData")]
public class BossData : ScriptableObject
{
    [SerializeField] private float      _keepDistance         = 9.4f;
    [SerializeField] private float      _keepDistanceDeadzone = 0.1f;
    [SerializeField] private int        _boltDamage     = 15;
    [SerializeField] private float      _boltSpeed      = 12.5f;
    [SerializeField] private float      _boltInterval   = 2.5f;
    [SerializeField] private float      _boltLifetime   = 3f;
    [SerializeField] private Sprite     _boltSprite;
    [SerializeField] private float      _summonInterval = 5f;
    [SerializeField] private int        _summonMinCount = 2;
    [SerializeField] private int        _summonMaxCount = 3;
    [SerializeField] private int        _summonCap      = 8;
    [SerializeField] private float      _summonRadius   = 2f;
    [SerializeField] private EnemyData  _ghostData;
    [SerializeField] private GameObject _boltPrefab;

    public float      KeepDistance         => _keepDistance;
    public float      KeepDistanceDeadzone => _keepDistanceDeadzone;
    public int        BoltDamage     => _boltDamage;
    public float      BoltSpeed      => _boltSpeed;
    public float      BoltInterval   => _boltInterval;
    public float      BoltLifetime   => _boltLifetime;
    public Sprite     BoltSprite     => _boltSprite;
    public float      SummonInterval => _summonInterval;
    public int        SummonMinCount => _summonMinCount;
    public int        SummonMaxCount => _summonMaxCount;
    public int        SummonCap      => _summonCap;
    public float      SummonRadius   => _summonRadius;
    public EnemyData  GhostData      => _ghostData;
    public GameObject BoltPrefab     => _boltPrefab;
}
