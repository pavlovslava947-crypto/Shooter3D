using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private Transform _firePoint;
    [SerializeField] private LayerMask _enemyLayer;
    [SerializeField] private LayerMask _obstacleLayer;
    [SerializeField] private float _range = 10f;
    [SerializeField] private float _damage = 20f;
    [SerializeField] private InputAction _fireAction;

    void Start()
    {
        _fireAction.Enable();
        _fireAction.performed += Shoot;
    }

    private void OnDestroy()
    {
        _fireAction.Disable();
        _fireAction.performed -= Shoot;
    }

    private void Shoot(InputAction.CallbackContext context)
    {
        Ray ray = new Ray(_firePoint.position, _firePoint.forward);

        Debug.DrawRay(_firePoint.position, _firePoint.forward * 100f, Color.red);

        if (Physics.Raycast(ray, out RaycastHit hit, _range, _obstacleLayer, QueryTriggerInteraction.Ignore)) return;

        if (Physics.Raycast(ray, out RaycastHit correctHit, _range, _enemyLayer, QueryTriggerInteraction.Ignore))
        {
            bool succes = correctHit.collider.TryGetComponent<IDamageble>(out var damageble);

            if(succes)
            {
                damageble.TakeDamage(_damage);
                Debug.Log("Урон нанесся");
            }
        }
    }
}
