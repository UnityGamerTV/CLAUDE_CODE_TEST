using UnityEngine;

// GameManager.Awake가 다른 오브젝트 Awake보다 먼저 OnStateChanged(Title)를 발행할 수 있고
// 구독은 OnEnable에서 이뤄지므로(전체 Awake 이후 실행) 최초 이벤트를 놓칠 수 있다.
// 그래서 Awake에서 기본으로 켜두고, OnStateChanged는 "끄는 용도"로만 쓴다.
public class TitlePanel : MonoBehaviour
{
    [SerializeField] private GameObject _panelRoot;

    private void Awake()
    {
        _panelRoot.SetActive(true);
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
        _panelRoot.SetActive(state == GameState.Title);
    }
}
