using UnityEngine;
using UnityEngine.InputSystem;

public class CameraLooker : MonoBehaviour
{
    [SerializeField] private InputActionReference _lookAction;
    [SerializeField] private Rigidbody _playerRb;   
    [SerializeField] private float _sensitivity = 5f;
    [SerializeField] private float _minAngle = -90f;
    [SerializeField] private float _maxAngle = 90f;

    private float _xRotation;
    private float _yaw;

    private void OnEnable()
    {
        _lookAction.action.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        _xRotation = transform.localEulerAngles.x;
        if (_xRotation > 180f) _xRotation -= 360f;
        _yaw = _playerRb.rotation.eulerAngles.y;
    }

    private void OnDisable() => _lookAction.action.Disable();

    private void Update()
    {
        Vector2 look = _lookAction.action.ReadValue<Vector2>();
        _yaw += look.x * _sensitivity;
        _xRotation = Mathf.Clamp(_xRotation - look.y * _sensitivity, _minAngle, _maxAngle);
        transform.localRotation = Quaternion.Euler(_xRotation, 0f, 0f); 
    }

    private void FixedUpdate()
    {
        _playerRb.MoveRotation(Quaternion.Euler(0f, _yaw, 0f)); 
    }
}