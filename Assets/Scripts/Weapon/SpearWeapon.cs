using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class SpearWeapon : IWeapon
{
    private readonly WeaponData                  _data;
    private readonly Transform                   _origin;
    private readonly ObjectPool<SpearProjectile> _pool;
    private readonly int                         _enemyMask;

    private float _cooldownTimer;

    public WeaponData Data          => _data;
    public int        Level         => 1;
    public int        CurrentDamage => _data.Damage;

    public SpearWeapon(WeaponData data, Transform origin)
    {
        _data      = data;
        _origin    = origin;
        _enemyMask = LayerMask.GetMask(Layers.Enemy, Layers.Boss);

        ObjectPool<SpearProjectile> pool = null;
        pool = new ObjectPool<SpearProjectile>(
            createFunc:      () =>
            {
                var proj = Object.Instantiate(_data.Prefab).GetComponent<SpearProjectile>();
                proj.Init(pool, _data);
                return proj;
            },
            actionOnGet:     p => p.gameObject.SetActive(true),
            actionOnRelease: p => p.gameObject.SetActive(false),
            actionOnDestroy: p => Object.Destroy(p.gameObject),
            collectionCheck: true,
            defaultCapacity: 10,
            maxSize:         50
        );
        _pool = pool;

        Prewarm(10);
    }

    public void Tick(float deltaTime)
    {
        _cooldownTimer -= deltaTime;
        if (_cooldownTimer > 0f) return;
        if (Fire()) _cooldownTimer = _data.Cooldown;
    }

    public void ApplyUpgrade(WeaponUpgradeType type) { }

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

        var proj = _pool.Get();
        proj.transform.position = _origin.position;
        proj.Launch(_origin, nearest, _data.ProjectileSpeed, _data.Damage,
                    _data.StageSprites[0], _data.ProjectileLifetime);
        SoundManager.Instance?.PlayFireSfx();
        return true;
    }

    private void Prewarm(int count)
    {
        var temp = new List<SpearProjectile>(count);
        for (int i = 0; i < count; i++) temp.Add(_pool.Get());
        foreach (var p in temp) _pool.Release(p);
    }
}
