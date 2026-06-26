using UnityEngine;

public class SpinningTopHealthPlayer : SpinningTopHealthBase
{
    protected override void Update()
    {
        base.Update();

        if(GameManager.Instance.defeatPanel.activeSelf)
            canBeDamaged = false;
    }

    public override void ReceiveDamage(float damage)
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

    protected override void Defeat()
    {
        base.Defeat();
        
        PlayerSingleton.Instance.top.defeated = true;
    }
}