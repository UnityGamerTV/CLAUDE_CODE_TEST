using System.Collections.Generic;
using UnityEngine;

public class AxeWeapon : IWeapon
{
    private readonly WeaponData     _data;
    private readonly Transform      _pivot;
    private readonly List<AxeOrbit> _orbits = new();

    private int _damageStacks;
    private int _cooldownStacks;
    private int _projectileStacks;

    public WeaponData Data          => _data;
    public int        Level         => 1 + _damageStacks + _cooldownStacks + _projectileStacks;
    public int        CurrentDamage => GetDamage();

    public AxeWeapon(WeaponData data, Transform origin)
    {
        _data = data;

        var pivotGo = new GameObject("AxePivot");
        pivotGo.transform.SetParent(origin, false);
        _pivot = pivotGo.transform;

        SpawnOrbits(_data.ProjectileCount);
    }

    public void Tick(float deltaTime)
    {
        _pivot.Rotate(Vector3.forward, _data.PivotAngularSpeed * deltaTime);
    }

    public void ApplyUpgrade(WeaponUpgradeType type)
    {
        switch (type)
        {
            case WeaponUpgradeType.Damage:
                _damageStacks++;
                foreach (var o in _orbits) o.UpdateSprite(Level);
                break;
            case WeaponUpgradeType.Cooldown:
                _cooldownStacks++;
                break;
            case WeaponUpgradeType.ExtraProjectile:
                _projectileStacks++;
                SpawnOrbits(1);
                break;
        }
    }

    public int GetDamage() =>
        Mathf.RoundToInt(_data.Damage * (1f + _data.UpgradeDamageRate * _damageStacks));

    public float GetHitCooldown() =>
        Mathf.Max(_data.CooldownFloor, _data.Cooldown * (1f - _data.UpgradeCooldownRate * _cooldownStacks));

    private void SpawnOrbits(int count)
    {
        for (int i = 0; i < count; i++)
        {
            var go    = Object.Instantiate(_data.Prefab, _pivot);
            var orbit = go.GetComponent<AxeOrbit>();
            orbit.Init(this);
            _orbits.Add(orbit);
        }
        Redistribute();
    }

    private void Redistribute()
    {
        int total = _orbits.Count;
        for (int i = 0; i < total; i++)
        {
            float rad = 360f / total * i * Mathf.Deg2Rad;
            _orbits[i].transform.localPosition = new Vector2(
                Mathf.Sin(rad) * _data.Range,
                Mathf.Cos(rad) * _data.Range
            );
        }
    }
}
