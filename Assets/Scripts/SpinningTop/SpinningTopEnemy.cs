using UnityEngine;

public class SpinningTopEnemy : SpinningTopBase
{
    protected override void Awake() =>
    base.Awake();

    protected override void Start() =>
        base.Start();

    protected override void FixedUpdate() =>
        base.FixedUpdate();

    protected override void Update()
    {
        base.Update();
    }

    public override void GetImpulse(string impulseType)
    {
    }

    protected override void OnCollisionEnter2D(Collision2D collision)
    {
        base.OnCollisionEnter2D(collision);
    }

    protected override void OnCollisionStay2D(Collision2D collision) =>
        base.OnCollisionStay2D(collision);

    protected override void OnCollisionExit2D(Collision2D collision) =>
        base.OnCollisionExit2D(collision);
}
