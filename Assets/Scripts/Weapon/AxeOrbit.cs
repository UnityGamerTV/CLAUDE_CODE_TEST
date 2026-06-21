using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class AxeOrbit : MonoBehaviour
{
    private AxeWeapon  _owner;
    private SpriteRenderer _sr;
    private readonly Dictionary<Collider2D, float> _hitTimers = new();
    private int _enemyLayer;
    private int _bossLayer;

    private void Awake()
    {
        if (!TryGetComponent(out _sr)) Debug.LogError("[AxeOrbit] Missing SpriteRenderer", this);
        _sr.sortingOrder = 1;
        _enemyLayer = LayerMask.NameToLayer(Layers.Enemy);
        _bossLayer  = LayerMask.NameToLayer(Layers.Boss);
    }

    public void Init(AxeWeapon owner)
    {
        _owner = owner;
        UpdateSprite(owner.Level);
    }

    public void UpdateSprite(int level)
    {
        var sprites = _owner.Data.StageSprites;
        if (sprites == null || sprites.Length == 0) return;
        _sr.sprite = sprites[level <= 2 ? 0 : level <= 4 ? 1 : 2];
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        int layer = other.gameObject.layer;
        if (layer != _enemyLayer && layer != _bossLayer) return;

        if (!_hitTimers.TryGetValue(other, out float timer) || timer <= 0f)
        {
            if (other.TryGetComponent<IDamageable>(out var target))
                target.TakeDamage(_owner.GetDamage());
            _hitTimers[other] = _owner.GetHitCooldown();
        }
    }

    private void Update()
    {
        transform.Rotate(Vector3.forward, _owner.Data.SelfSpinSpeed * Time.deltaTime);

        var keys = new List<Collider2D>(_hitTimers.Keys);
        foreach (var k in keys)
        {
            if (_hitTimers[k] > 0f)
                _hitTimers[k] -= Time.deltaTime;
        }
    }
}
