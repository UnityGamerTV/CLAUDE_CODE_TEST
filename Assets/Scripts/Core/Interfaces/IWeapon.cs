public interface IWeapon
{
    WeaponData Data  { get; }
    int        Level { get; }
    void Tick(float deltaTime);
    void ApplyUpgrade(WeaponUpgradeType type);
}
