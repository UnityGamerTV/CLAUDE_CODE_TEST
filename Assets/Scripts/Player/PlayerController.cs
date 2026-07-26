using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerController : MonoBehaviour, IDamageable
{
    [SerializeField] private PlayerData _data;
    [SerializeField] private Sprite[]   _sprites;

    private PlayerWeapons  _weapons;
    private Rigidbody2D    _rb;
    private SpriteRenderer _sr;
    private Vector2        _moveInput;

    private int   _currentHp;
    private bool  _isInvincible;
    private float _invincibleTimer;
    private float _damageTimer;

    private int   _animFrame;
    private float _animTimer;

    private int _statHpLevel;
    private int _statSpeedLevel;
    private int _statRadiusLevel;

    public PlayerWeapons Weapons      => _weapons;
    public int           MaxHP        => _data.MaxHp + _data.HpPerLevel * _statHpLevel;
    public int           CurrentHP    => _currentHp;
    public bool          IsAlive      => _currentHp > 0;
    public float         MoveSpeed    => _data.MoveSpeed * (1f + _data.MoveSpeedBuffRate * _statSpeedLevel);
    public float         PickupRadius => _data.PickupRadius * (1f + _data.PickupRadiusBuffRate * _statRadiusLevel);
    private int _currentLevel    = 1;
    private int _currentLevelExp = 0;

    public int CurrentLevel => _currentLevel;
    public int CurrentExp   => _currentLevelExp;
    public int ExpToNext    => GetExpToNext(_currentLevel);

    public void AddExp(int amount)
    {
        _currentLevelExp += amount;
        bool leveledUp = false;
        while (_currentLevelExp >= GetExpToNext(_currentLevel))
        {
            _currentLevelExp -= GetExpToNext(_currentLevel);
            _currentLevel++;
            leveledUp = true;
        }
        if (leveledUp)
            GameManager.Instance.ChangeState(GameState.LevelUpPaused);
    }

    public void ApplyStat(StatKind type, float amount)
    {
        switch (type)
        {
            case StatKind.MaxHP:
                _statHpLevel++;
                _currentHp = Mathf.Min(_currentHp + (int)amount, MaxHP);
                break;
            case StatKind.MoveSpeed:    _statSpeedLevel++;  break;
            case StatKind.PickupRadius: _statRadiusLevel++; break;
        }
    }

    private int GetExpToNext(int level)
    {
        var table = _data.ExpToNextTable;
        return level >= 1 && level <= table.Length
            ? table[level - 1]
            : _data.ExpToNextFormulaScale * level + _data.ExpToNextFormulaOffset;
    }

    private void Awake()
    {
        if (!TryGetComponent(out _rb)) Debug.LogError("[PlayerController] Missing Rigidbody2D", this);
        if (!TryGetComponent(out _sr)) Debug.LogError("[PlayerController] Missing SpriteRenderer", this);
        if (!TryGetComponent(out _weapons)) Debug.LogError("[PlayerController] Missing PlayerWeapons", this);
        _currentHp = _data.MaxHp;
    }

    private void Update()
    {
        HandleMovementInput();
        HandleLevelUpInput();
        TickInvincible();
        UpdateAnimation();
    }

    private void HandleMovementInput()
    {
        if (GameManager.Instance.State == GameState.Playing)
        {
            _moveInput = new Vector2(
                Input.GetAxisRaw("Horizontal"),
                Input.GetAxisRaw("Vertical")
            ).normalized;
        }
        else
        {
            _moveInput = Vector2.zero;
        }
    }

    private void HandleLevelUpInput()
    {
        if (GameManager.Instance.State != GameState.LevelUpPaused) return;

        if (Input.GetKeyDown(KeyCode.Alpha1)) OnCardSelected(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) OnCardSelected(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) OnCardSelected(2);
    }

    private void TickInvincible()
    {
        if (!_isInvincible) return;

        _invincibleTimer -= Time.deltaTime;
        if (_invincibleTimer <= 0f) _isInvincible = false;
    }

    private void UpdateAnimation()
    {
        bool isMoving = _moveInput != Vector2.zero;
        if (isMoving)
        {
            _animTimer -= Time.deltaTime;
            if (_animTimer <= 0f)
            {
                _animFrame = 1 - _animFrame;
                _animTimer = _data.AnimInterval;
                _sr.sprite = _sprites[_animFrame];
            }
        }
        else
        {
            _animFrame = 0;
            _animTimer = 0f;
            _sr.sprite = _sprites[0];
        }

        if (_moveInput.x < 0f)      _sr.flipX = true;
        else if (_moveInput.x > 0f) _sr.flipX = false;
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = _moveInput * MoveSpeed;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (_isInvincible || !other.CompareTag(Tags.Enemy)) return;

        _damageTimer -= Time.fixedDeltaTime;
        if (_damageTimer > 0f) return;

        TakeDamage(_data.ContactDamage);
        _damageTimer = _data.ContactDamageInterval;
    }

    public void TakeDamage(int amount)
    {
        if (_isInvincible) return;

        _currentHp      -= amount;
        _isInvincible    = true;
        _invincibleTimer = _data.InvincibleTime;

        SoundManager.Instance?.PlayImpactSfx();
        StartCoroutine(HitFlashRoutine());
        CameraShaker.Instance?.ShakeOnce();

        if (_currentHp <= 0)
            GameManager.Instance.ChangeState(GameState.GameOver);
    }

    private IEnumerator HitFlashRoutine()
    {
        _sr.color = Color.red;
        yield return new WaitForSeconds(_data.HitFlashDuration);
        _sr.color = Color.white;
    }

    private void OnCardSelected(int index) => LevelUpPanel.Instance?.Select(index);
}
