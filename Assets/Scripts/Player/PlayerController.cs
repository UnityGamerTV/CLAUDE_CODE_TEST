using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;

    private Rigidbody2D _rb;
    private Vector2 _moveInput;

    private void Awake()
    {
        TryGetComponent(out _rb);
    }

    private void Update()
    {
        if (GameManager.Instance.State == GameState.Playing && !GameManager.Instance.IsPaused)
        {
            _moveInput = new Vector2(
                Input.GetAxisRaw("Horizontal"),
                Input.GetAxisRaw("Vertical")
            ).normalized;
        }
        else
        {
            _moveInput = Vector2.zero;
        }

        if (GameManager.Instance.State == GameState.LevelUpPaused)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) OnCardSelected(0);
            if (Input.GetKeyDown(KeyCode.Alpha2)) OnCardSelected(1);
            if (Input.GetKeyDown(KeyCode.Alpha3)) OnCardSelected(2);
        }
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = _moveInput * _moveSpeed;
    }

    private void OnCardSelected(int index) { }
}
