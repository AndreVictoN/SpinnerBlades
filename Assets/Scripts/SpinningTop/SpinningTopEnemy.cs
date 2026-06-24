using UnityEngine;

public class SpinningTopEnemy : SpinningTopBase
{
    [SerializeField] private SpinningTopHealthEnemy _health;

    protected override void Awake() =>
    base.Awake();

    protected override void Start()
    {
        base.Start();

        _health = GetComponent<SpinningTopHealthEnemy>();
    }

    protected override void FixedUpdate() =>
        base.FixedUpdate();

    protected override void Update()
    {
        base.Update();
    }

    protected override void HandleRotation()
    {
        if(defeated) return;

        float spin = Mathf.Clamp01(Mathf.Abs(rb.angularVelocity) / maxSpinVelocity);

        rb.linearVelocity = direction * maxSpeed * spin * 2;
    }

    public override void GetImpulse(string impulseType)
    {
    }

    public override void ChangeMaxSpinVelocity()
    {
        if(_health && !defeated)
        {
            maxSpinVelocity = initialMaxSpinVelocity * _health.GetHealthPercentage();
            rb.angularVelocity = maxSpinVelocity;
        }
    }


    protected override void OnCollisionEnter2D(Collision2D collision) =>
        base.OnCollisionEnter2D(collision);

    protected override void OnCollisionStay2D(Collision2D collision) =>
        base.OnCollisionStay2D(collision);

    protected override void OnCollisionExit2D(Collision2D collision) =>
        base.OnCollisionExit2D(collision);

    public SpinningTopHealthEnemy GetHealthEnemy() => _health;
}
