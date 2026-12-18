using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerJump : MonoBehaviour
{
    [SerializeField] private InputActionReference _jumpAction;
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private float _jumpForce;

    private bool _isGrounded;

    private void OnEnable()
    {
        _jumpAction.action.Enable();
        _jumpAction.action.performed += Jump;
    }

    private void OnDisable()
    {
        _jumpAction.action.Disable();
        _jumpAction.action.performed -= Jump;
    }

    private void Jump(InputAction.CallbackContext context)
    {
       if(_isGrounded) _rb.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = false;
        }
    }
}
