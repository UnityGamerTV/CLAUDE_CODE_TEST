using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "Game/PlayerData")]
public class PlayerData : ScriptableObject
{
    [SerializeField] private int   _maxHp                 = 100;
    [SerializeField] private float _moveSpeed             = 7.8f;
    [SerializeField] private float _pickupRadius          = 2.3f;
    [SerializeField] private float _invincibleTime        = 0.5f;
    [SerializeField] private float _contactDamageInterval = 0.5f;
    [SerializeField] private float _hitFlashDuration      = 0.1f;
    [SerializeField] private float _animInterval          = 0.2f;
    [SerializeField] private int   _contactDamage         = 1;
    [SerializeField] private int   _hpPerLevel            = 20;
    [SerializeField] private float _moveSpeedBuffRate     = 0.10f;
    [SerializeField] private float _pickupRadiusBuffRate  = 0.30f;
    [SerializeField] private int[] _expToNextTable        = { 5, 7, 10, 13, 15 };
    [SerializeField] private int   _expToNextFormulaScale  = 5;
    [SerializeField] private int   _expToNextFormulaOffset = -10;

    public int   MaxHp                 => _maxHp;
    public float MoveSpeed             => _moveSpeed;
    public float PickupRadius          => _pickupRadius;
    public float InvincibleTime        => _invincibleTime;
    public float ContactDamageInterval => _contactDamageInterval;
    public float HitFlashDuration      => _hitFlashDuration;
    public float AnimInterval          => _animInterval;
    public int   ContactDamage         => _contactDamage;
    public int   HpPerLevel            => _hpPerLevel;
    public float MoveSpeedBuffRate     => _moveSpeedBuffRate;
    public float PickupRadiusBuffRate  => _pickupRadiusBuffRate;
    public int[] ExpToNextTable        => _expToNextTable;
    public int   ExpToNextFormulaScale  => _expToNextFormulaScale;
    public int   ExpToNextFormulaOffset => _expToNextFormulaOffset;
}
