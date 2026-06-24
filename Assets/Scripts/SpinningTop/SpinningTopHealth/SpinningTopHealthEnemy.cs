using UnityEngine;

public class SpinningTopHealthEnemy : SpinningTopHealthBase
{
    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        base.Update();

        if(GameManager.Instance.defeatPanel.activeSelf)
            canBeDamaged = false;
    }

    public override void ReceiveDamage(int damage)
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

    public override void TriggerDefeat()
    {
        base.TriggerDefeat();
    }

    protected override void Defeat()
    {
        base.Defeat();

        EnemySingleton.Instance.top.defeated = true;
    }
}
