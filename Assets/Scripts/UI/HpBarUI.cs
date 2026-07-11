using UnityEngine;
using UnityEngine.UI;

public class HpBarUI : MonoBehaviour
{
    [SerializeField] private Image _fillImage;

    private IDamageable _target;

    private void Start()
    {
        var go = GameObject.FindWithTag(Tags.Player);
        if (go != null && go.TryGetComponent<IDamageable>(out var player))
            Bind(player);
    }

    public void Bind(IDamageable target)
    {
        _target = target;
    }

    private void Update()
    {
        if (_target == null) return;
        _fillImage.fillAmount = _target.MaxHP > 0 ? (float)_target.CurrentHP / _target.MaxHP : 0f;
    }
}
