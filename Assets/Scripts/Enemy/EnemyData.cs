using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Game/EnemyData")]
public class EnemyData : ScriptableObject
{
    [SerializeField] private int      _maxHP                 = 10;
    [SerializeField] private float    _moveSpeed             = 2.3f;
    [SerializeField] private int      _attackPower           = 5;
    [SerializeField] private int      _dropExp               = 1;
    [SerializeField] private Sprite[] _sprites;
    [SerializeField] private float    _animInterval          = 0.2f;
    [SerializeField] private float    _contactDamageInterval = 0.5f;
    [SerializeField] private float    _hitFlashDuration      = 0.1f;

    public int      MaxHP                 => _maxHP;
    public float    MoveSpeed             => _moveSpeed;
    public int      AttackPower           => _attackPower;
    public int      DropExp               => _dropExp;
    public Sprite[] Sprites               => _sprites;
    public float    AnimInterval          => _animInterval;
    public float    ContactDamageInterval => _contactDamageInterval;
    public float    HitFlashDuration      => _hitFlashDuration;
}
