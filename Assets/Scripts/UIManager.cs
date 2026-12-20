using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private Image _healthsBar;
    [SerializeField] private TextMeshProUGUI _healthText;
    [SerializeField] private TextMeshProUGUI _bulletText;
    [SerializeField] private HealthSystem _healthSystem;
    [SerializeField] private PlayerShooter _playerShooter;
    [SerializeField] private CameraLooker _cameraLooker;
    [SerializeField] private GameObject _defeatPanel;
    [SerializeField] private GameObject _exitPanel;
    [SerializeField] private InputActionReference _exitAct;

    private float _maxHealth = 100f;

    void Start()
    {
        _healthSystem.PlayerHealthChanged += UpdateUI;
        _healthSystem.PlayerDie += UpdateUI;

        _playerShooter.BulletAmoutChanged += UpdateUI;

        _exitAct.action.performed += ShowExitPanel;
    }

    private void OnDisable()
    {
        _healthSystem.PlayerHealthChanged -= UpdateUI;
        _healthSystem.PlayerDie -= UpdateUI;

        _playerShooter.BulletAmoutChanged -= UpdateUI;

        _exitAct.action.performed -= ShowExitPanel;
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

    private void UpdateUI()
    {
        _defeatPanel.SetActive(true);

        EnableGameParameters();
    }

    private void EnableGameParameters()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        _cameraLooker.enabled = false;
        Time.timeScale = 0f;
    }

    private void DisableGameParameters()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        _cameraLooker.enabled = true;
        Time.timeScale = 1f;
    }

    public void OnRepeatButton()
    {
        DisableGameParameters();

        SceneManager.LoadSceneAsync("WinterArena");
    }

    private void ShowExitPanel(InputAction.CallbackContext context)
    {
        _exitPanel.SetActive(true);

        EnableGameParameters();
    }

    public void OnExitPanelExitButton()
    {
        _exitPanel.SetActive(false);

        DisableGameParameters();
    }

    public void OnExitButton()
    {
        Application.Quit();
    }
}
