using UnityEngine;

public class LevelUpPanel : Singleton<LevelUpPanel>
{
    [SerializeField] private GameObject    _panelRoot;
    [SerializeField] private UpgradeCardUI[] _cards;

    private PlayerController _player;
    private UpgradeData[]    _current;

    protected override void Awake()
    {
        base.Awake();
        _panelRoot.SetActive(false);
    }

    private void Start()
    {
        var go = GameObject.FindWithTag(Tags.Player);
        if (go != null) _player = go.GetComponent<PlayerController>();
        GameManager.Instance.OnStateChanged += OnStateChanged;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= OnStateChanged;
    }

    private void OnStateChanged(GameState state)
    {
        if (state == GameState.LevelUpPaused)
            Show();
        else
            _panelRoot.SetActive(false);
    }

    private void Show()
    {
        _current = UpgradeCardSelector.Shuffle3(_player);
        for (int i = 0; i < _cards.Length; i++)
        {
            UpgradeData data = i < _current.Length ? _current[i] : null;
            _cards[i].Bind(data, OnCardClicked);
        }
        _panelRoot.SetActive(true);
    }

    public void Select(int index)
    {
        if (_current == null || index < 0 || index >= _current.Length) return;
        ApplyAndResume(_current[index]);
    }

    private void OnCardClicked(UpgradeData data) => ApplyAndResume(data);

    private void ApplyAndResume(UpgradeData data)
    {
        UpgradeService.Apply(data, _player);
        GameManager.Instance.ChangeState(GameState.Playing);
    }
}
