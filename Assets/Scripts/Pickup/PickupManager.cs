using UnityEngine;
using UnityEngine.Pool;

public class PickupManager : Singleton<PickupManager>
{
    [SerializeField] private ExpGemController _gemPrefab;

    private ObjectPool<ExpGemController> _pool;
    private Transform                    _playerTransform;
    private PlayerController             _playerController;

    protected override void Awake()
    {
        base.Awake();
        _pool = new ObjectPool<ExpGemController>(
            createFunc:      () => Instantiate(_gemPrefab, transform),
            actionOnGet:     g  => g.gameObject.SetActive(true),
            actionOnRelease: g  => g.gameObject.SetActive(false),
            actionOnDestroy: g  => Destroy(g.gameObject),
            defaultCapacity: 30,
            maxSize:         100
        );
    }

    private void Start()
    {
        var go = GameObject.FindWithTag(Tags.Player);
        if (go != null)
        {
            _playerTransform  = go.transform;
            _playerController = go.GetComponent<PlayerController>();
        }
    }

    public void Spawn(Vector2 pos, int expAmount)
    {
        if (_playerTransform == null) return;
        ExpGemController gem = _pool.Get();
        gem.Init(pos, expAmount, _playerTransform, _playerController.PickupRadius);
    }

    public void Return(ExpGemController gem) => _pool.Release(gem);
}
