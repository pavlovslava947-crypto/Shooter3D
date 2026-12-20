using System;
using UnityEngine;

public class HealthSystem : MonoBehaviour, IDamageble
{
    [SerializeField] private float _currentHealth = 100f;

    public event Action<float> PlayerHealthChanged;
    public event Action PlayerDie;
    public float CurrentHealth => _currentHealth;

    public void TakeDamage(float amout)
    {
        AudioController.Instance.PlaySound("hit");
        AudioController.Instance.RandomPitch(0.9f, 1.4f);

        _currentHealth -= amout;

        if (gameObject.tag == "Player")
        {
            PlayerHealthChanged?.Invoke(CurrentHealth);
        }

        Debug.Log($"хп: {_currentHealth}, имя: {gameObject.name}");

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    public void IncreaseHealth(float amout)
    {
        if (_currentHealth >= 100f) return;

        _currentHealth += amout;

        if (_currentHealth >= 100f) _currentHealth = 100f;

        PlayerHealthChanged?.Invoke(CurrentHealth);

        Debug.Log(_currentHealth.ToString());
    }

    private void Die()
    {
        if (gameObject.tag == "Player") PlayerDie?.Invoke();

        if (gameObject.tag == "Enemy") Destroy(gameObject);
    }
}
