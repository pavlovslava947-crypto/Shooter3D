using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private Transform _firePoint;
    [SerializeField] private LayerMask _enemyLayer;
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

        if (Physics.Raycast(ray, out RaycastHit raycastHit, Mathf.Infinity, _enemyLayer))
        {
            Debug.DrawRay(_firePoint.position, _firePoint.forward * 100f, Color.red);
            Debug.Log(raycastHit.collider.gameObject.name);
        }
    }
}
