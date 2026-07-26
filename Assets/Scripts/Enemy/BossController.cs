using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class BossController : MonoBehaviour, IDamageable
{
    [SerializeField] private EnemyData _necData;
    [SerializeField] private BossData  _bossData;

    private Rigidbody2D    _rb;
    private SpriteRenderer _sr;
    private Transform      _playerTransform;
    private IDamageable    _player;
    private ObjectPool<EnemyProjectile> _boltPool;
    private readonly List<EnemyController> _activeGhosts = new();

    private int   _currentHp;
    private float _damageTimer;
    private float _boltTimer;
    private float _summonTimer;
    private int   _animFrame;
    private float _animTimer;

    public int  MaxHP     => _necData != null ? _necData.MaxHP : 0;
    public int  CurrentHP => _currentHp;
    public bool IsAlive   => _currentHp > 0;

    private void Awake()
    {
        if (!TryGetComponent(out _rb)) Debug.LogError("[BossController] Missing Rigidbody2D", this);
        if (!TryGetComponent(out _sr)) Debug.LogError("[BossController] Missing SpriteRenderer", this);

        ObjectPool<EnemyProjectile> pool = null;
        pool = new ObjectPool<EnemyProjectile>(
            createFunc:      () =>
            {
                var proj = Instantiate(_bossData.BoltPrefab).GetComponent<EnemyProjectile>();
                proj.Init(pool);
                return proj;
            },
            actionOnGet:     p => p.gameObject.SetActive(true),
            actionOnRelease: p => p.gameObject.SetActive(false),
            actionOnDestroy: p => Destroy(p.gameObject),
            collectionCheck: true,
            defaultCapacity: 10,
            maxSize:         30
        );
        _boltPool = pool;
    }

    private void Start()
    {
        var playerGo = GameObject.FindWithTag(Tags.Player);
        if (playerGo != null)
        {
            _playerTransform = playerGo.transform;
            playerGo.TryGetComponent(out _player);
        }

        _currentHp   = _necData.MaxHP;
        _sr.sprite   = _necData.Sprites[0];
        _boltTimer   = _bossData.BoltInterval;
        _summonTimer = _bossData.SummonInterval;
    }

    private void Update()
    {
        if (GameManager.Instance.State != GameState.Playing) return;
        if (_playerTransform == null) return;

        UpdateAnimation();
        UpdateFacing();
        TickBolt();
        TickSummon();
    }

    private void UpdateAnimation()
    {
        _animTimer -= Time.deltaTime;
        if (_animTimer <= 0f)
        {
            _animFrame = 1 - _animFrame;
            _animTimer = _necData.AnimInterval;
            _sr.sprite = _necData.Sprites[_animFrame];
        }
    }

    private void UpdateFacing()
    {
        float dx = _playerTransform.position.x - transform.position.x;
        if (dx < 0f)      _sr.flipX = true;
        else if (dx > 0f) _sr.flipX = false;
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance.State != GameState.Playing) return;
        if (_playerTransform == null) return;

        Vector2 toPlayer = (Vector2)_playerTransform.position - _rb.position;
        float   distance = toPlayer.magnitude;
        float   diff     = distance - _bossData.KeepDistance;
        if (Mathf.Abs(diff) < _bossData.KeepDistanceDeadzone) return;

        Vector2 dir    = toPlayer.normalized * Mathf.Sign(diff);
        Vector2 newPos = _rb.position + dir * (_necData.MoveSpeed * Time.fixedDeltaTime);
        _rb.MovePosition(newPos);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (GameManager.Instance.State != GameState.Playing) return;
        if (!other.CompareTag(Tags.Player)) return;

        _damageTimer -= Time.fixedDeltaTime;
        if (_damageTimer > 0f) return;

        _player?.TakeDamage(_necData.AttackPower);
        _damageTimer = _necData.ContactDamageInterval;
    }

    private void TickBolt()
    {
        _boltTimer -= Time.deltaTime;
        if (_boltTimer > 0f) return;
        _boltTimer = _bossData.BoltInterval;
        FireBolt();
    }

    private void FireBolt()
    {
        Vector2 dir  = ((Vector2)_playerTransform.position - (Vector2)transform.position).normalized;
        var     proj = _boltPool.Get();
        proj.transform.position = transform.position;
        proj.Launch(dir, _bossData.BoltSpeed, _bossData.BoltDamage, _bossData.BoltSprite, _bossData.BoltLifetime);
        SoundManager.Instance?.PlayBossFireSfx();
    }

    private void TickSummon()
    {
        _summonTimer -= Time.deltaTime;
        if (_summonTimer > 0f) return;
        _summonTimer = _bossData.SummonInterval;
        SummonGhosts();
    }

    private void SummonGhosts()
    {
        _activeGhosts.RemoveAll(g => g == null || !g.gameObject.activeInHierarchy || g.Data != _bossData.GhostData);

        int freeSlots = _bossData.SummonCap - _activeGhosts.Count;
        if (freeSlots <= 0) return;

        int count = Mathf.Min(freeSlots, Random.Range(_bossData.SummonMinCount, _bossData.SummonMaxCount + 1));
        for (int i = 0; i < count; i++)
        {
            Vector2 pos   = (Vector2)transform.position + Random.insideUnitCircle * _bossData.SummonRadius;
            var     ghost = EnemySpawner.Instance.SpawnAt(_bossData.GhostData, pos);
            _activeGhosts.Add(ghost);
        }
    }

    public void TakeDamage(int amount)
    {
        if (!IsAlive) return;
        _currentHp -= amount;
        if (_currentHp <= 0)
            Die();
        else
            StartCoroutine(HitFlashRoutine());
    }

    private void Die()
    {
        for (int i = 0; i < _necData.DropExp; i++)
            PickupManager.Instance.Spawn(transform.position, 1);
        GameManager.Instance.AddKill();
        GameManager.Instance.ChangeState(GameState.Clear);
        gameObject.SetActive(false);
    }

    private IEnumerator HitFlashRoutine()
    {
        _sr.color = Color.red;
        yield return new WaitForSeconds(_necData.HitFlashDuration);
        _sr.color = Color.white;
    }
}
