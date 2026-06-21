using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class KnifeProjectile : MonoBehaviour
{
    private ObjectPool<KnifeProjectile> _pool;
    private Rigidbody2D                 _rb;
    private SpriteRenderer              _sr;
    private int                         _damage;
    private float                       _lifeTimer;
    private bool                        _despawned;
    private int                         _enemyLayer;
    private int                         _bossLayer;

    private void Awake()
    {
        if (!TryGetComponent(out _rb)) Debug.LogError("[KnifeProjectile] Missing Rigidbody2D", this);
        if (!TryGetComponent(out _sr)) Debug.LogError("[KnifeProjectile] Missing SpriteRenderer", this);
        _sr.sortingOrder = 1;
        _enemyLayer = LayerMask.NameToLayer(Layers.Enemy);
        _bossLayer  = LayerMask.NameToLayer(Layers.Boss);
    }

    public void Init(ObjectPool<KnifeProjectile> pool) => _pool = pool;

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
        int layer = other.gameObject.layer;
        if (layer != _enemyLayer && layer != _bossLayer) return;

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
