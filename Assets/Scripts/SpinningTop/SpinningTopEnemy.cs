using UnityEngine;

public class SpinningTopEnemy : SpinningTopBase
{
    [SerializeField] private SpinningTopHealthEnemy _health;

    protected override void Start()
    {
        base.Start();

        _health = GetComponent<SpinningTopHealthEnemy>();
    }

    protected override void HandleRotation()
    {
        if(defeated) return;

        float spin = Mathf.Clamp01(Mathf.Abs(rb.angularVelocity) / maxSpinVelocity);

        rb.linearVelocity = direction * maxSpeed * spin * 2;
    }

    public override void ChangeMaxSpinVelocity()
    {
        if(_health && !defeated)
        {
            maxSpinVelocity = initialMaxSpinVelocity * _health.GetHealthPercentage();
            rb.angularVelocity = maxSpinVelocity;
        }
    }

    public SpinningTopHealthEnemy GetHealthEnemy() => _health;
}
