using Unity.Cinemachine;
using UnityEngine;

[RequireComponent(typeof(CinemachineImpulseSource))]
public class CameraShaker : Singleton<CameraShaker>
{
    [SerializeField] private float _hitForce            = 0.35f;
    [SerializeField] private float _bossForceMultiplier  = 3f;

    private CinemachineImpulseSource _impulseSource;

    protected override void Awake()
    {
        base.Awake();
        if (!TryGetComponent(out _impulseSource)) Debug.LogError("[CameraShaker] Missing CinemachineImpulseSource", this);
    }

    private void OnEnable()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnBossSpawned += OnBossSpawned;
    }

    private void OnDisable()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnBossSpawned -= OnBossSpawned;
    }

    public void ShakeOnce()
    {
        _impulseSource.GenerateImpulseWithForce(_hitForce);
    }

    public void ShakeBoss()
    {
        _impulseSource.GenerateImpulseWithForce(_hitForce * _bossForceMultiplier);
    }

    private void OnBossSpawned(IDamageable boss) => ShakeBoss();
}
