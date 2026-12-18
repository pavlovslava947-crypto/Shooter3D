using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMover : MonoBehaviour
{
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private float _movementSpeed = 5f;

    private Vector2 _moveDir;
    private bool _isMoving;

    void Start()
    {
        _moveAction.action.Enable();

        _moveAction.action.performed += OnPerformed;
        _moveAction.action.canceled += OnCancel;
    }

    private void OnDisable()
    {
        _moveAction.action.Disable();

        _moveAction.action.performed -= OnPerformed;
        _moveAction.action.canceled -= OnCancel;
    }


    void Update()
    {
        if (!_isMoving) return;

        _moveDir = _moveAction.action.ReadValue<Vector2>();
    }

    private void OnPerformed(InputAction.CallbackContext context)
    {
        _isMoving = true;
    }

    private void OnCancel(InputAction.CallbackContext context)
    {
        _isMoving = false;
        _rb.linearVelocity = Vector3.zero;
    }

    private void FixedUpdate()
    {
        if (!_isMoving) return;

        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 dir = forward * _moveDir.y + right * _moveDir.x;
        if(dir.sqrMagnitude > 1f) dir.Normalize();

        _rb.linearVelocity = new Vector3(dir.x * _movementSpeed, _rb.linearVelocity.y, dir.z * _movementSpeed);
    }
}
