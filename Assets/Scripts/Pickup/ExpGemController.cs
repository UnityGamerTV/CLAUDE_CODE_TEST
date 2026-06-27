using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ExpGemController : MonoBehaviour, IPickup
{
    private const float MagnetSpeed = 18.8f;

    private Rigidbody2D      _rb;
    private int              _expAmount;
    private bool             _isMagnetized;
    private Transform        _playerTransform;
    private PlayerController _player;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    public void Init(Vector2 pos, int expAmount, Transform playerTransform, PlayerController player)
    {
        transform.position = pos;
        _expAmount         = expAmount;
        _playerTransform   = playerTransform;
        _player            = player;
        _isMagnetized      = false;
    }

    private void Update()
    {
        if (_isMagnetized || _playerTransform == null) return;

        if (Vector2.Distance(transform.position, _playerTransform.position) < _player.PickupRadius)
            _isMagnetized = true;
    }

    private void FixedUpdate()
    {
        if (!_isMagnetized || _playerTransform == null) return;

        Vector2 newPos = Vector2.MoveTowards(
            _rb.position,
            _playerTransform.position,
            MagnetSpeed * Time.fixedDeltaTime
        );
        _rb.MovePosition(newPos);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(Tags.Player)) return;
        OnPickup();
    }

    public void OnPickup()
    {
        _player?.AddExp(_expAmount);
        PickupManager.Instance.Return(this);
    }
}
