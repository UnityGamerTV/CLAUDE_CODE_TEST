using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class EnemyController : MonoBehaviour, IDamageable
{
    private EnemyData      _data;
    private Rigidbody2D    _rb;
    private SpriteRenderer _sr;
    private Transform      _playerTransform;
    private IDamageable    _player;

    private int     _currentHp;
    private float   _damageTimer;
    private int     _animFrame;
    private float   _animTimer;
    private Vector2 _moveDir;

    public int       MaxHP     => _data != null ? _data.MaxHP : 0;
    public int       CurrentHP => _currentHp;
    public bool      IsAlive   => _currentHp > 0;
    public EnemyData Data      => _data;

    private void Awake()
    {
        if (!TryGetComponent(out _rb)) Debug.LogError("[EnemyController] Missing Rigidbody2D", this);
        if (!TryGetComponent(out _sr)) Debug.LogError("[EnemyController] Missing SpriteRenderer", this);
    }

    public void Init(EnemyData data, Transform playerTransform, IDamageable player)
    {
        _data            = data;
        _currentHp       = data.MaxHP;
        _damageTimer     = 0f;
        _animFrame       = 0;
        _animTimer       = 0f;
        _sr.sprite       = data.Sprites[0];
        _sr.color        = Color.white;
        _playerTransform = playerTransform;
        _player          = player;
    }

    private void Update()
    {
        if (GameManager.Instance.State != GameState.Playing) return;
        if (_playerTransform == null) return;

        UpdateMoveDir();
        UpdateAnimation();
        UpdateFacing();
    }

    private void UpdateMoveDir()
    {
        _moveDir = ((Vector2)_playerTransform.position - (Vector2)transform.position).normalized;
    }

    private void UpdateAnimation()
    {
        _animTimer -= Time.deltaTime;
        if (_animTimer <= 0f)
        {
            _animFrame = 1 - _animFrame;
            _animTimer = _data.AnimInterval;
            _sr.sprite = _data.Sprites[_animFrame];
        }
    }

    private void UpdateFacing()
    {
        if (_moveDir.x < 0f)      _sr.flipX = true;
        else if (_moveDir.x > 0f) _sr.flipX = false;
    }

    private void FixedUpdate()
    {
        if (_playerTransform == null) return;

        MoveTowardsPlayer();
    }

    private void MoveTowardsPlayer()
    {
        Vector2 newPos = Vector2.MoveTowards(
            _rb.position,
            _playerTransform.position,
            _data.MoveSpeed * Time.fixedDeltaTime
        );
        _rb.MovePosition(newPos);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (GameManager.Instance.State != GameState.Playing) return;
        if (!other.CompareTag(Tags.Player)) return;

        _damageTimer -= Time.fixedDeltaTime;
        if (_damageTimer > 0f) return;

        _player?.TakeDamage(_data.AttackPower);
        _damageTimer = _data.ContactDamageInterval;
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
        for (int i = 0; i < _data.DropExp; i++)
            PickupManager.Instance.Spawn(transform.position, 1);
        GameManager.Instance.AddKill();
        EnemySpawner.Instance.Return(this);
    }

    private IEnumerator HitFlashRoutine()
    {
        _sr.color = Color.red;
        yield return new WaitForSeconds(_data.HitFlashDuration);
        _sr.color = Color.white;
    }
}
