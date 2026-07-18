using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class EnemyProjectile : MonoBehaviour
{
    private ObjectPool<EnemyProjectile> _pool;
    private Rigidbody2D                 _rb;
    private SpriteRenderer              _sr;
    private int                         _damage;
    private float                       _lifeTimer;
    private bool                        _despawned;
    private int                         _playerLayer;

    private void Awake()
    {
        if (!TryGetComponent(out _rb)) Debug.LogError("[EnemyProjectile] Missing Rigidbody2D", this);
        if (!TryGetComponent(out _sr)) Debug.LogError("[EnemyProjectile] Missing SpriteRenderer", this);
        _sr.sortingOrder = 1;
        _playerLayer = LayerMask.NameToLayer(Layers.Player);
    }

    public void Init(ObjectPool<EnemyProjectile> pool) => _pool = pool;

    public void Launch(Vector2 direction, float speed, int damage, Sprite sprite, float lifetime)
    {
        _despawned         = false;
        _damage            = damage;
        _lifeTimer         = lifetime;
        _sr.sprite         = sprite;
        _rb.linearVelocity = direction * speed;
        transform.rotation = Quaternion.Euler(0f, 0f, Vector2.SignedAngle(Vector2.up, direction));
    }

    private void Update()
    {
        _lifeTimer -= Time.deltaTime;
        if (_lifeTimer <= 0f) Despawn();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer != _playerLayer) return;

        if (other.TryGetComponent<IDamageable>(out var target))
            target.TakeDamage(_damage);

        Despawn();
    }

    private void Despawn()
    {
        if (_despawned) return;
        _despawned = true;
        _rb.linearVelocity = Vector2.zero;
        _pool.Release(this);
    }
}
