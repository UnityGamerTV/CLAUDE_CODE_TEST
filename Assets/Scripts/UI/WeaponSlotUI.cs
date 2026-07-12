using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WeaponSlotUI : MonoBehaviour
{
    [SerializeField] private WeaponKind _kind;
    [SerializeField] private Image      _icon;
    [SerializeField] private TMP_Text   _damageText;

    private PlayerWeapons _weapons;

    private void Start()
    {
        var go = GameObject.FindWithTag(Tags.Player);
        if (go != null) go.TryGetComponent(out _weapons);
    }

    // gameObject 자체를 끄면 Update가 멈춰 나중에 무기를 얻어도 다시 켜질 기회가 없으므로,
    // Graphic.enabled로만 표시/숨김을 토글한다.
    private void Update()
    {
        IWeapon weapon = null;
        bool owned = _weapons != null && _weapons.TryGet(_kind, out weapon);
        _icon.enabled       = owned;
        _damageText.enabled = owned;
        if (!owned) return;

        _icon.sprite      = weapon.Data.StageSprites[0];
        _damageText.text  = weapon.CurrentDamage.ToString();
    }
}
