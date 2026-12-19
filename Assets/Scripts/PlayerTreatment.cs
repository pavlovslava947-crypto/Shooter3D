using System;
using UnityEngine;

public class PlayerTreatment : MonoBehaviour
{
    [SerializeField] private float _treatmentAmout = 10f;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            HealthSystem playerHealth = other.GetComponent<HealthSystem>();
            playerHealth.IncreaseHealth(_treatmentAmout);

            Destroy(gameObject);
        }
    }

}
