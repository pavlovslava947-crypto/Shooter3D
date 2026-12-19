using UnityEngine;

public class HealthSystem : MonoBehaviour, IDamageble
{
    [SerializeField] private float _currentHealth = 100f;

    public float CurrentHealth => _currentHealth;

    public void TakeDamage(float amout)
    {
        _currentHealth -= amout;

        Debug.Log($"хп: {_currentHealth}, имя: {gameObject.name}");

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}
