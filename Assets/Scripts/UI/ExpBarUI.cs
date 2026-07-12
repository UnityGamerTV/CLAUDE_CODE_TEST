using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ExpBarUI : MonoBehaviour
{
    [SerializeField] private TMP_Text _levelText;
    [SerializeField] private Image    _fillImage;

    private PlayerController _player;

    private void Start()
    {
        var go = GameObject.FindWithTag(Tags.Player);
        if (go != null) go.TryGetComponent(out _player);
    }

    private void Update()
    {
        if (_player == null) return;

        _levelText.text = $"Lv.{_player.CurrentLevel}";
        _fillImage.fillAmount = _player.ExpToNext > 0 ? (float)_player.CurrentExp / _player.ExpToNext : 0f;
    }
}
