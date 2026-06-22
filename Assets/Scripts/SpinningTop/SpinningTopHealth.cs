using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpinningTopHealth : MonoBehaviour
{
    private int CurrentHealth;
    private int FullHealth = 10;

    [SerializeField] private HealthBar HealthBar;
    [SerializeField] private GameObject DefeatPanel;

    private void Start()
    {
        CurrentHealth = FullHealth;
        HealthBar.ChangeHealthBar(CurrentHealth, FullHealth);
        DefeatPanel.SetActive(false);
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
        CurrentHealth -= damage;
        CurrentHealth = Mathf.Max(CurrentHealth,0);
        HealthBar.ChangeHealthBar(CurrentHealth, FullHealth);

        if (CurrentHealth <= 0)
        {
            Defeat();
        }
    }  

    public void TriggerDefeat()
    {
        if (DefeatPanel.activeSelf) return;
        Defeat();
    }

    private void Defeat()
    {
        DefeatPanel.SetActive(true);
        enabled = false;
    }  
}