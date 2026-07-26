using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class KnifeWeapon : IWeapon
{
    private readonly WeaponData                  _data;
    private readonly Transform                   _origin;
    private readonly ObjectPool<KnifeProjectile> _pool;
    private readonly int                         _enemyMask;

    private int   _damageStacks;
    private int   _cooldownStacks;
    private int   _projectileStacks;
    private float _cooldownTimer;

    public WeaponData Data          => _data;
    public int        Level         => 1 + _damageStacks + _cooldownStacks + _projectileStacks;
    public int        CurrentDamage => Mathf.RoundToInt(_data.Damage * (1f + _data.UpgradeDamageRate * _damageStacks));

    public KnifeWeapon(WeaponData data, Transform origin)
    {
        _data      = data;
        _origin    = origin;
        _enemyMask = LayerMask.GetMask(Layers.Enemy, Layers.Boss);

        ObjectPool<KnifeProjectile> pool = null;
        pool = new ObjectPool<KnifeProjectile>(
            createFunc:      () =>
            {
                var proj = Object.Instantiate(_data.Prefab).GetComponent<KnifeProjectile>();
                proj.Init(pool);
                return proj;
            },
            actionOnGet:     p => p.gameObject.SetActive(true),
            actionOnRelease: p => p.gameObject.SetActive(false),
            actionOnDestroy: p => Object.Destroy(p.gameObject),
            collectionCheck: true,
            defaultCapacity: 50,
            maxSize: 200
        );
        _pool = pool;

        Prewarm(50);
    }

    public void Tick(float deltaTime)
    {
        _cooldownTimer -= deltaTime;
        if (_cooldownTimer > 0f) return;
        if (Fire())
        {
            float cd = Mathf.Max(_data.CooldownFloor, _data.Cooldown * (1f - _data.UpgradeCooldownRate * _cooldownStacks));
            _cooldownTimer = cd;
        }
    }

    public void ApplyUpgrade(WeaponUpgradeType type)
    {
        switch (type)
        {
            case WeaponUpgradeType.Damage:         _damageStacks++;     break;
            case WeaponUpgradeType.Cooldown:        _cooldownStacks++;   break;
            case WeaponUpgradeType.ExtraProjectile: _projectileStacks++; break;
        }
    }

    private bool Fire()
    {
        var hits = Physics2D.OverlapCircleAll(_origin.position, _data.Range, _enemyMask);
        if (hits.Length == 0) return false;

        Transform nearest  = null;
        float     minSqDst = float.MaxValue;
        foreach (var h in hits)
        {
            float sq = ((Vector2)(h.transform.position - _origin.position)).sqrMagnitude;
            if (sq < minSqDst) { minSqDst = sq; nearest = h.transform; }
        }

        Vector2 dir    = ((Vector2)(nearest.position - _origin.position)).normalized;
        int     damage = CurrentDamage;
        Sprite  sprite = _data.StageSprites[Level <= 2 ? 0 : Level <= 4 ? 1 : 2];
        int     count  = _data.ProjectileCount + _projectileStacks;

        Vector2 perp        = new Vector2(-dir.y, dir.x);
        float   startOffset = -_data.ProjectileSpreadOffset * (count - 1) / 2f;

        for (int i = 0; i < count; i++)
        {
            Vector2 spawnOffset = perp * (startOffset + _data.ProjectileSpreadOffset * i);
            Vector3 spawnPos    = _origin.position + (Vector3)spawnOffset;

            var proj = _pool.Get();
            proj.transform.position = spawnPos;
            proj.Launch(dir, _data.ProjectileSpeed, damage, sprite, _data.ProjectileLifetime);
        }
        SoundManager.Instance?.PlayFireSfx();
        return true;
    }

    private void Prewarm(int count)
    {
        var temp = new List<KnifeProjectile>(count);
        for (int i = 0; i < count; i++) temp.Add(_pool.Get());
        foreach (var p in temp) _pool.Release(p);
    }
}
