using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpinningTopHealth : MonoBehaviour
{
    private int CurrentHealth;
    private int FullHealth = 10;

    [SerializeField] private HealthBar HealthBar;

    private void Start()
    {
        CurrentHealth = FullHealth;
        HealthBar.ChangeHealthBar(CurrentHealth, FullHealth);
    }

    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            ReceiveDamage(2);
        }
    }

    private void ReceiveDamage(int damage)
    {
        CurrentHealth -= damage;
        HealthBar.ChangeHealthBar(CurrentHealth, FullHealth);
    }    
}