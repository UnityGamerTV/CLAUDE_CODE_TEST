using System.Collections.Generic;
using UnityEngine;

public static class UpgradeCardSelector
{
    public static UpgradeData[] Shuffle3(PlayerController player)
    {
        var all = Resources.LoadAll<UpgradeData>("Upgrades");
        var eligible = new List<UpgradeData>();

        foreach (var data in all)
        {
            switch (data.Category)
            {
                case UpgradeCategory.NewWeapon:
                    if (!player.Weapons.TryGet(data.TargetWeapon, out _))
                        eligible.Add(data);
                    break;
                case UpgradeCategory.WeaponBuff:
                    if (player.Weapons.TryGet(data.TargetWeapon, out _))
                        eligible.Add(data);
                    break;
                case UpgradeCategory.StatBuff:
                    eligible.Add(data);
                    break;
            }
        }

        for (int i = eligible.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (eligible[i], eligible[j]) = (eligible[j], eligible[i]);
        }

        int count = Mathf.Min(3, eligible.Count);
        var result = new UpgradeData[count];
        for (int i = 0; i < count; i++)
            result[i] = eligible[i];
        return result;
    }
}
