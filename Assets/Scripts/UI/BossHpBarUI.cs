using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class BossHpBarUI : MonoBehaviour
{
    [SerializeField] private Image _fillImage;
    [SerializeField] private float _slideDuration = 0.4f;

    private RectTransform _rect;
    private Vector2       _shownPos;
    private Vector2       _hiddenPos;
    private IDamageable   _target;
    private Coroutine     _slideRoutine;

    private void Awake()
    {
        if (!TryGetComponent(out _rect)) Debug.LogError("[BossHpBarUI] Missing RectTransform", this);

        _shownPos  = _rect.anchoredPosition;
        _hiddenPos = new Vector2(_shownPos.x, -_rect.rect.height);
        _rect.anchoredPosition = _hiddenPos;
    }

    private void OnEnable()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnBossSpawned  += OnBossSpawned;
        GameManager.Instance.OnStateChanged += OnStateChanged;
    }

    private void OnDisable()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnBossSpawned  -= OnBossSpawned;
        GameManager.Instance.OnStateChanged -= OnStateChanged;
    }

    private void Update()
    {
        if (_target == null) return;
        _fillImage.fillAmount = _target.MaxHP > 0 ? (float)_target.CurrentHP / _target.MaxHP : 0f;
    }

    private void OnBossSpawned(IDamageable boss)
    {
        _target = boss;
        SlideTo(_shownPos);
    }

    private void OnStateChanged(GameState state)
    {
        if (state != GameState.Clear && state != GameState.GameOver) return;
        _target = null;
        SlideTo(_hiddenPos);
    }

    private void SlideTo(Vector2 target)
    {
        if (_slideRoutine != null) StopCoroutine(_slideRoutine);
        _slideRoutine = StartCoroutine(SlideRoutine(target));
    }

    private IEnumerator SlideRoutine(Vector2 target)
    {
        Vector2 start = _rect.anchoredPosition;
        float   t     = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / _slideDuration;
            _rect.anchoredPosition = Vector2.Lerp(start, target, Mathf.Clamp01(t));
            yield return null;
        }
        _rect.anchoredPosition = target;
    }
}
