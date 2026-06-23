using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpinningTopHealth : MonoBehaviour
{
    public bool isDefeated;

    private int _currentHealth;
    private int _fullHealth = 10;

    [SerializeField] private HealthBar _healthBar;

    private void Start()
    {
        isDefeated = false;

        _currentHealth = _fullHealth;
        _healthBar.ChangeHealthBar(_currentHealth, _fullHealth);
    }

    private void Update()
    {
        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            ReceiveDamage(2);
        }
    }

    private void ReceiveDamage(int damage)
    {
        _currentHealth -= damage;
        _currentHealth = Mathf.Max(_currentHealth,0);
        _healthBar.ChangeHealthBar(_currentHealth, _fullHealth);

        PlayerSingleton.Instance.top.ChangeMaxSpinVelocity();
        GameManager.Instance?.UpdateVelocityToMinigame(GetHealthPercentage());

        if (_currentHealth <= 0)
        {
            Defeat();
        }
    }  

    public void TriggerDefeat()
    {
        if(isDefeated && enabled)
            return;

        Defeat();
    }

    private void Defeat()
    {
        if(_currentHealth != 0)
        {
            _currentHealth = 0;
            _healthBar.ChangeHealthBar(_currentHealth, _fullHealth);
        }

        isDefeated = true;
        enabled = false;
    }

    public float GetHealthPercentage() => (float) _currentHealth / _fullHealth;
}