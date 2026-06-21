using System.Collections.Generic;
using UnityEngine;

public class PlayerWeapons : MonoBehaviour
{
    private readonly List<(WeaponKind kind, IWeapon weapon)> _weapons = new();

    private void Start()
    {
        AddWeapon(WeaponKind.Knife);
        AddWeapon(WeaponKind.Axe);
        AddWeapon(WeaponKind.Spear);
    }

    private void Update()
    {
        if (GameManager.Instance.State != GameState.Playing) return;

        foreach (var (_, weapon) in _weapons)
            weapon.Tick(Time.deltaTime);
    }

    public void AddWeapon(WeaponKind kind)
    {
        var data = Resources.Load<WeaponData>($"Weapons/{kind}Data");
        if (data == null)
        {
            Debug.LogError($"[PlayerWeapons] WeaponData not found: Weapons/{kind}Data");
            return;
        }

        IWeapon weapon = kind switch
        {
            WeaponKind.Knife  => new KnifeWeapon(data, transform),
            WeaponKind.Axe    => new AxeWeapon(data, transform),
            WeaponKind.Spear  => new SpearWeapon(data, transform),
            _                 => null
        };
        if (weapon == null) return;
        _weapons.Add((kind, weapon));
    }

    public bool TryGet(WeaponKind kind, out IWeapon weapon)
    {
        foreach (var entry in _weapons)
        {
            if (entry.kind == kind) { weapon = entry.weapon; return true; }
        }
        weapon = null;
        return false;
    }
}
