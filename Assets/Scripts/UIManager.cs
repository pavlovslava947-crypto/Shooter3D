using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private Image _healthsBar;
    [SerializeField] private TextMeshProUGUI _healthText;
    [SerializeField] private TextMeshProUGUI _bulletText;
    [SerializeField] private HealthSystem _healthSystem;
    [SerializeField] private PlayerShooter _playerShooter;

    private float _maxHealth = 100f;

    void Start()
    {
        _healthSystem.PlayerHealthChanged += UpdateUI;
        _playerShooter.BulletAmoutChanged += UpdateUI;
    }

    private void OnDisable()
    {
        _healthSystem.PlayerHealthChanged -= UpdateUI;
        _playerShooter.BulletAmoutChanged -= UpdateUI;
    }


    private void UpdateUI(float health)
    {
        _healthsBar.fillAmount = health / _maxHealth;
        _healthText.text = health.ToString();
    }

    private void UpdateUI(int amout)
    {
        _bulletText.text = amout.ToString();
    }
}
