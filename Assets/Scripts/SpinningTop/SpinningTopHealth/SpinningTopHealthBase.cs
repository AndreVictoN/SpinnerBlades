using UnityEngine;

public abstract class SpinningTopHealthBase : MonoBehaviour
{
    public bool isDefeated;
    protected float damageTimer;
    protected int fullHealth = 10;
    protected float currentHealth;
    protected bool canBeDamaged = true;
    [SerializeField] protected HealthBar healthBar;

    private bool _doubleDamage = false;

    public void SetDoubleDamage(bool value) => _doubleDamage = value;
    public bool IsDoubleDamage() => _doubleDamage;

    protected virtual void Start()
    {
        damageTimer = 0;
        isDefeated = false;
        canBeDamaged = true;
        currentHealth = fullHealth;
        healthBar.ChangeHealthBar(currentHealth, fullHealth);
    }

    protected virtual void Update()
    {
        if (damageTimer >= 0)
            StartTimer();
    }

    protected virtual void StartTimer()
    {
        damageTimer -= Time.deltaTime;
    }

    public virtual void ReceiveDamage(float damage)
    {
        if(EnemySingleton.Instance.top.defeated || PlayerSingleton.Instance.top.defeated) return;

        if (!canBeDamaged || damageTimer > 0) return;
        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);
        healthBar.ChangeHealthBar(currentHealth, fullHealth);
    }

    public virtual void TriggerDefeat()
    {
        if (isDefeated && enabled)
            return;
        Defeat();
    }

    protected virtual void Defeat()
    {
        if (currentHealth != 0)
        {
            currentHealth = 0;
            healthBar.ChangeHealthBar(currentHealth, fullHealth);
        }
        isDefeated = true;
        enabled = false;
    }

    public float GetCurrentHealth() => currentHealth;
    public void SetCanBeDamaged(bool canBe) => canBeDamaged = canBe;
    public float GetHealthPercentage() => (float)currentHealth / fullHealth;
}