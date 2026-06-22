using DG.Tweening;
using UnityEngine;

public class SpinningTopPlayer : SpinningTopBase
{
    [Header("Defeat Condition")]
    [SerializeField] private float _minSpinSpeed = 150f;
    [SerializeField] private SpinningTopHealth _health;
    private bool _defeated = false;

    protected override void Awake() =>
        base.Awake();

    protected override void Start()
    {
        base.Start();

        _health = GetComponent<SpinningTopHealth>();
    }

    protected override void FixedUpdate() =>
        base.FixedUpdate();

    protected override void Update()
    {
        base.Update();

        if (_health != null && !_defeated && Mathf.Abs(rb.angularVelocity) < _minSpinSpeed)
        {
            _defeated = true;
            _health.TriggerDefeat();
        }
    }

    public override void GetImpulse(string impulseColor)
    {
        if (impulseColor.Equals("green"))
        {
            rb.angularVelocity = maxSpinVelocity;
        } else if (impulseColor.Equals("yellow"))
        {
            rb.angularVelocity = maxSpinVelocity * 0.75f;
        } else if (impulseColor.Equals("orange"))
        {
            rb.angularVelocity = maxSpinVelocity * 0.5f;
        } else if (impulseColor.Equals("red"))
        {
            rb.angularVelocity *= 0.9f;
        }
    }

    protected override void OnCollisionEnter2D(Collision2D collision)
    {
        base.OnCollisionEnter2D(collision);

        if(collision.gameObject.CompareTag("Arena"))
            rb.angularVelocity *= 0.98f;
    }

    protected override void OnCollisionStay2D(Collision2D collision) =>
        base.OnCollisionStay2D(collision);

    protected override void OnCollisionExit2D(Collision2D collision) =>
        base.OnCollisionExit2D(collision);
}