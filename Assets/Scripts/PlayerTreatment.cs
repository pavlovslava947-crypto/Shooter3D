using System;
using System.Linq;
using UnityEngine;

public class PlayerTreatment : MonoBehaviour
{
    [SerializeField] private float _treatmentAmout = 10f;
    [SerializeField] private float _radius = 3f;
    [SerializeField] private LayerMask _kitLaeyr;

    private Collider[] _foundMedKits = new Collider[100];

    private void OnEnable()
    {
        MedKitInit();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            AudioController.Instance.PlaySound("med");
            AudioController.Instance.RandomPitch(0.8f, 1.4f);

            HealthSystem playerHealth = other.GetComponent<HealthSystem>();

            playerHealth.IncreaseHealth(_treatmentAmout);

            Destroy(gameObject);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _radius);
    }

    private void MedKitInit()
    {
        _foundMedKits = Physics.OverlapSphere(transform.position, _radius, _kitLaeyr);

        foreach (Collider hit in _foundMedKits)
        {
            if (hit.gameObject != gameObject)
            {
                Destroy(gameObject);
                return;
            }
        }
    }

}
