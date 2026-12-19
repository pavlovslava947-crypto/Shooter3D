using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private LayerMask _enemyLayer;
    [SerializeField] private LayerMask _obstacleLayer;
    [SerializeField] private float _range = 10f;
    [SerializeField] private float _damage = 20f;
    [SerializeField] private int _cuurentBulletAmout = 5;
    [SerializeField] private InputAction _fireAction;
    [SerializeField] private InputActionReference _reloadAction;

    private int _maxBulletAmout;

    public event Action<int> BulletAmoutChanged;

    void Start()
    {
        _fireAction.Enable();
        _reloadAction.action.Enable();

        _fireAction.performed += Shoot;
        _reloadAction.action.performed += Reload;

        _maxBulletAmout = _cuurentBulletAmout;
    }

    private void OnDestroy()
    {
        _fireAction.Disable();
        _reloadAction.action.Disable();

        _fireAction.performed -= Shoot;
        _reloadAction.action.performed -= Reload;
    }

    private void Shoot(InputAction.CallbackContext context)
    {
        if (_cuurentBulletAmout <= 0)
        {
            AudioController.Instance.PlaySound("none");
            AudioController.Instance.RandomPitch(0.9f, 1.3f);

            return;
        }

        _animator.SetTrigger("Shoot");

        AudioController.Instance.PlaySound("shoot");
        AudioController.Instance.RandomPitch(0.9f, 1.3f);

        _cuurentBulletAmout--;

        BulletAmoutChanged?.Invoke(_cuurentBulletAmout);

        Ray ray = new Ray(_firePoint.position, _firePoint.forward);

        Debug.DrawRay(_firePoint.position, _firePoint.forward * 100f, Color.red);

        if (Physics.Raycast(ray, out RaycastHit hit, _range, _obstacleLayer, QueryTriggerInteraction.Ignore)) return;

        if (Physics.Raycast(ray, out RaycastHit correctHit, _range, _enemyLayer, QueryTriggerInteraction.Ignore))
        {
            bool succes = correctHit.collider.TryGetComponent<IDamageble>(out var damageble);

            if (succes)
            {
                damageble.TakeDamage(_damage);
                Debug.Log("Урон нанесся");
            }
        }
    }

    private void Reload(InputAction.CallbackContext context)
    {
        AudioController.Instance.PlaySound("reload");
        AudioController.Instance.RandomPitch(0.9f, 1.3f);

        _animator.SetTrigger("Reload");

        _cuurentBulletAmout = _maxBulletAmout;

        BulletAmoutChanged?.Invoke(_cuurentBulletAmout);
    }
}
