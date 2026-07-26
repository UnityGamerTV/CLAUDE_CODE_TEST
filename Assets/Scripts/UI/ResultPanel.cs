using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResultPanel : Singleton<ResultPanel>
{
    [SerializeField] private GameObject _panelRoot;
    [SerializeField] private TMP_Text   _titleText;
    [SerializeField] private TMP_Text   _survivalTimeText;
    [SerializeField] private TMP_Text   _killCountText;
    [SerializeField] private TMP_Text   _levelText;
    [SerializeField] private Button     _restartButton;

    private PlayerController _player;

    protected override void Awake()
    {
        base.Awake();
        _panelRoot.SetActive(false);
        _restartButton.onClick.AddListener(() => GameManager.Instance.Restart());
    }

    private void Start()
    {
        var go = GameObject.FindWithTag(Tags.Player);
        if (go != null) go.TryGetComponent(out _player);
    }

    private void OnEnable()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnStateChanged += OnStateChanged;
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= OnStateChanged;
    }

    private void OnStateChanged(GameState state)
    {
        if (state == GameState.GameOver)
            Show("GAME OVER");
        else if (state == GameState.Clear)
            Show("CLEAR");
        else
            _panelRoot.SetActive(false);
    }

    private void Show(string title)
    {
        _titleText.text = title;

        float elapsed = GameManager.Instance.ElapsedTime;
        int   m       = (int)(elapsed / 60);
        int   s       = (int)(elapsed % 60);
        _survivalTimeText.text = $"생존 시간 {m:00}:{s:00}";

        _killCountText.text = $"처치 수 {GameManager.Instance.KillCount}";
        _levelText.text     = _player != null ? $"최종 레벨 {_player.CurrentLevel}" : "최종 레벨 -";

        _panelRoot.SetActive(true);
    }
}
