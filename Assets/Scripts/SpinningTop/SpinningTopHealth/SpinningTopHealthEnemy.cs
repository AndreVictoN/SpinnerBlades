using UnityEngine;

public class SpinningTopHealthEnemy : SpinningTopHealthBase
{
    protected override void Update()
    {
        base.Update();

        if(GameManager.Instance.winPanel.activeSelf)
            canBeDamaged = false;
    }

    public override void ReceiveDamage(float damage)
    {
        base.ReceiveDamage(damage);

        EnemySingleton.Instance.top.ChangeMaxSpinVelocity();

        if (currentHealth <= 0)
        {
            Defeat();
        } else
        {
            damageTimer = 1f;
        }
    }

    protected override void Defeat()
    {
        base.Defeat();

        EnemySingleton.Instance.top.defeated = true;
    }
}
