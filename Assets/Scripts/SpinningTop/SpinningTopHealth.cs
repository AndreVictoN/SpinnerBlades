using System;
using Unity.VisualScripting;
using UnityEngine;

public class SpinningTopHealth : MonoBehaviour
{
    [SerializeField] private int MaxHealth = 100;

    public int CurrentHp {get; private set;}
    public System.Action<int, int> OnHealthChanged;

    private void Start()
    {
        CurrentHp = MaxHealth;
        OnHealthChanged?.Invoke(CurrentHp, MaxHealth);
    }
    public void ReceiveDamage(int damage)
    {
        CurrentHp -= damage;
        OnHealthChanged?.Invoke(CurrentHp, MaxHealth);

        if (CurrentHp <= 0)
        {
            DestroySpinningTop();
        }
    }

    void DestroySpinningTop()
    {
        Destroy(gameObject);
    }
}