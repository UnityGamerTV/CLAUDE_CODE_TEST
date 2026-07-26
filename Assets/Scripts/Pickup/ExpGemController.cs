using UnityEngine;

public class ExpGemController : MonoBehaviour, IPickup
{
    [SerializeField] private float _magnetSpeed = 18.8f;

    private int       _expAmount;
    private bool      _isMagnetized;
    private Transform _playerTransform;
    private float     _pickupRadius;

    public void Init(Vector2 pos, int expAmount, Transform playerTransform, float pickupRadius)
    {
        transform.position = pos;
        _expAmount       = expAmount;
        _playerTransform = playerTransform;
        _pickupRadius    = pickupRadius;
        _isMagnetized    = false;
    }

    private void Update()
    {
        if (_playerTransform == null) return;

        if (!_isMagnetized)
        {
            if (Vector2.Distance(transform.position, _playerTransform.position) < _pickupRadius)
                _isMagnetized = true;
            return;
        }

        transform.position = Vector2.MoveTowards(
            transform.position,
            _playerTransform.position,
            _magnetSpeed * Time.deltaTime
        );
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(Tags.Player)) return;
        if (other.TryGetComponent<PlayerController>(out var player))
            OnPickup(player);
    }

    public void OnPickup(PlayerController player)
    {
        player.AddExp(_expAmount);
        SoundManager.Instance?.PlayPickupSfx();
        PickupManager.Instance.Return(this);
    }
}
