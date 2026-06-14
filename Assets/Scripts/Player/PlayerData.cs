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

    public int   MaxHp                 => _maxHp;
    public float MoveSpeed             => _moveSpeed;
    public float PickupRadius          => _pickupRadius;
    public float InvincibleTime        => _invincibleTime;
    public float ContactDamageInterval => _contactDamageInterval;
    public float HitFlashDuration      => _hitFlashDuration;
    public float AnimInterval          => _animInterval;
    public int   ContactDamage         => _contactDamage;
}
