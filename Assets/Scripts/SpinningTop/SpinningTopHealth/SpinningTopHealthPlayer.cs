using UnityEngine;

public class SpinningTopHealthPlayer : SpinningTopHealthBase
{
    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        base.Update();

        if(GameManager.Instance.winPanel.activeSelf)
            canBeDamaged = false;
    }

    public override void ReceiveDamage(int damage)
    {
        base.ReceiveDamage(damage);

        PlayerSingleton.Instance.top.ChangeMaxSpinVelocity();
        GameManager.Instance?.UpdateVelocityToMinigame(GetHealthPercentage());

        if (currentHealth <= 0)
        {
            Defeat();
        } else
        {
            damageTimer = 0.5f;
        }
    }  

    public override void TriggerDefeat()
    {
        base.TriggerDefeat();
    }

    protected override void Defeat()
    {
        base.Defeat();
        
        PlayerSingleton.Instance.top.defeated = true;
    }
}