using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class SpearProjectile : MonoBehaviour
{
    private enum SpearState { Orbit, Chase }

    private ObjectPool<SpearProjectile> _pool;
    private WeaponData                  _weaponData;
    private Rigidbody2D                 _rb;
    private SpriteRenderer              _sr;
    private Transform                   _player;
    private Transform                   _target;
    private IDamageable                 _targetDamageable;
    private float                       _speed;
    private int                         _damage;
    private float                       _lifeTimer;
    private bool                        _despawned;
    private int                         _enemyLayer;
    private int                         _bossLayer;

    private SpearState _state;
    private float      _orbitAngle;
    private float      _orbitTimer;

    private void Awake()
    {
        if (!TryGetComponent(out _rb)) Debug.LogError("[SpearProjectile] Missing Rigidbody2D", this);
        if (!TryGetComponent(out _sr)) Debug.LogError("[SpearProjectile] Missing SpriteRenderer", this);
        _enemyLayer = LayerMask.NameToLayer(Layers.Enemy);
        _bossLayer  = LayerMask.NameToLayer(Layers.Boss);
    }

    public void Init(ObjectPool<SpearProjectile> pool, WeaponData data)
    {
        _pool       = pool;
        _weaponData = data;
    }

    public void Launch(Transform player, Transform target, float speed, int damage, Sprite sprite, float lifetime)
    {
        _despawned = false;
        _player    = player;
        _target    = target;
        _target.TryGetComponent(out _targetDamageable);
        _speed     = speed;
        _damage    = damage;
        _lifeTimer = lifetime;
        _sr.sprite = sprite;

        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        _orbitAngle = angle;
        _orbitTimer = _weaponData.OrbitDuration;
        _state      = SpearState.Orbit;

        transform.position = (Vector2)player.position
                           + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * _weaponData.OrbitRadius;
        _rb.linearVelocity = Vector2.zero;
    }

    private void Update()
    {
        if (_state == SpearState.Orbit) UpdateOrbit();
        else                             UpdateChase();
    }

    private void UpdateOrbit()
    {
        _orbitAngle += _weaponData.OrbitAngularSpeed * Mathf.Deg2Rad * Time.deltaTime;
        transform.position = (Vector2)_player.position
                           + new Vector2(Mathf.Cos(_orbitAngle), Mathf.Sin(_orbitAngle)) * _weaponData.OrbitRadius;

        _orbitTimer -= Time.deltaTime;
        if (_orbitTimer <= 0f) BeginChase();
    }

    private void BeginChase()
    {
        _state = SpearState.Chase;
        Vector2 initDir = _target != null
            ? ((Vector2)(_target.position - transform.position)).normalized
            : new Vector2(Mathf.Cos(_orbitAngle + Mathf.PI * 0.5f), Mathf.Sin(_orbitAngle + Mathf.PI * 0.5f));
        _rb.linearVelocity = initDir * _speed;
    }

    private void UpdateChase()
    {
        SteerTowardTarget();
        FaceTarget();

        _lifeTimer -= Time.deltaTime;
        if (_lifeTimer <= 0f) Despawn();
    }

    private void SteerTowardTarget()
    {
        if (_target == null || _targetDamageable == null || !_targetDamageable.IsAlive) return;

        Vector2 currentDir = _rb.linearVelocity.normalized;
        if (currentDir == Vector2.zero) currentDir = Vector2.up;
        Vector2 targetDir  = ((Vector2)(_target.position - transform.position)).normalized;

        float angle    = Vector2.SignedAngle(currentDir, targetDir);
        float maxTurn  = _weaponData.HomingTurnRate * Time.deltaTime;
        float turned   = Mathf.Clamp(angle, -maxTurn, maxTurn);
        Vector2 newDir = (Vector2)(Quaternion.Euler(0f, 0f, turned) * currentDir);

        _rb.linearVelocity = newDir * _speed;
    }

    private void FaceTarget()
    {
        bool targetValid = _target != null && _targetDamageable != null && _targetDamageable.IsAlive;
        Vector2 dir = targetValid
            ? ((Vector2)(_target.position - transform.position)).normalized
            : _rb.linearVelocity.normalized;
        if (dir == Vector2.zero) return;
        transform.rotation = Quaternion.Euler(0f, 0f, Vector2.SignedAngle(Vector2.up, dir));
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        int layer = other.gameObject.layer;
        if (layer != _enemyLayer && layer != _bossLayer) return;

        if (other.TryGetComponent<IDamageable>(out var target))
            target.TakeDamage(_damage);

        Despawn();
    }

    private void Despawn()
    {
        if (_despawned) return;
        _despawned         = true;
        _rb.linearVelocity = Vector2.zero;
        _pool.Release(this);
    }
}
