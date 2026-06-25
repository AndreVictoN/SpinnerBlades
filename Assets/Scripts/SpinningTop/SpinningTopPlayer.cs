using UnityEngine;

public class SpinningTopPlayer : SpinningTopBase
{
    public RuntimeAnimatorController controllerTop1;
    public RuntimeAnimatorController controllerTop2;

    [SerializeField] private SpinningTopHealthPlayer _health;

    private float pastVelocity;

    protected override void Awake()
    {
        base.Awake();

        SetAnimatorController();
    }

    private void SetAnimatorController()
    {
        Animator animator = gameObject.GetComponent<Animator>();

        if (PlayerPrefs.GetInt("SpinningTop") == 1)
            animator.runtimeAnimatorController = controllerTop2;
        else
            animator.runtimeAnimatorController = controllerTop1;
    }

    protected override void Start()
    {
        base.Start();

        _health = GetComponent<SpinningTopHealthPlayer>();
    }

    protected override void FixedUpdate() =>
        base.FixedUpdate();

    protected override void Update()
    {
        base.Update();

        if (_health && !defeated && Mathf.Abs(rb.angularVelocity) < minSpinSpeed)
        {
            canMove = false;
            defeated = true;
            _health.TriggerDefeat();
        }
    }

    protected override void HandleRotation()
    {
        if (rb.angularVelocity < minSpinSpeed)
        {
            rb.angularVelocity = 0;
            canMove = false;
        } else
        {
            float spin = Mathf.Clamp01(Mathf.Abs(rb.angularVelocity) / maxSpinVelocity);

            rb.linearVelocity = direction * maxSpeed * spin * 2;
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

    public override void ChangeMaxSpinVelocity()
    {
        if(_health && !defeated)
        {
            maxSpinVelocity = initialMaxSpinVelocity * _health.GetHealthPercentage();
            rb.angularVelocity = maxSpinVelocity;
        }
    }

    protected override void OnCollisionEnter2D(Collision2D collision)
    {
        base.OnCollisionEnter2D(collision);

        if(collision.gameObject.CompareTag("Arena"))
            rb.angularVelocity *= 0.98f;
        else if (collision.gameObject.CompareTag("Enemy"))
        {
            pastVelocity = rb.angularVelocity;

            CheckDamage(collision);
        }
    }

    private void CheckDamage(Collision2D collision)
    {
        SpinningTopHealthEnemy enemyHealth = EnemySingleton.Instance.top.GetHealthEnemy();
        Rigidbody2D enemyRb = EnemySingleton.Instance.top.GetRigidBody2D();

        float playerSpin = Mathf.Abs(rb.angularVelocity);
        float enemySpin = Mathf.Abs(enemyRb.angularVelocity);

        float ratio = playerSpin / Mathf.Max(enemySpin, 1f);

        if (ratio < 0.75f)
        {
            _health.ReceiveDamage(1);
        } else if (ratio <= 1.25f)
        {
            _health.ReceiveDamage(1);
            enemyHealth.ReceiveDamage(1);
        } else
        {
            enemyHealth.ReceiveDamage(1);
        }
    }

    /*protected override void CheckDamage(Collision2D collision)
    {
        float enemyHealth = EnemySingleton.Instance.top.GetHealthEnemy().GetCurrentHealth();
        int healthDiff = (int) Mathf.Abs(enemyHealth - _health.GetCurrentHealth());

        float enemySpin = EnemySingleton.Instance.top.GetRigidBody2D().angularVelocity;
        float spinDiff = 0;

        if(healthDiff == 0)
        {
            spinDiff = enemySpin - rb.angularVelocity;
        } else if(healthDiff > 0)
        {
            if (healthDiff == 1) spinDiff = (enemySpin - (enemySpin * 0.05f)) * rb.angularVelocity;
            else spinDiff = (enemySpin - (enemySpin * (0.05f * 3 * healthDiff))) * rb.angularVelocity;
        } else if(healthDiff < 0)
        {
            
        }

        if(spinDiff >= 0)
        {
            _health.ReceiveDamage(1);
        }
    }*/

    protected override void OnCollisionStay2D(Collision2D collision) =>
        base.OnCollisionStay2D(collision);

    protected override void OnCollisionExit2D(Collision2D collision)
    {
        base.OnCollisionExit2D(collision);

        if (collision.gameObject.CompareTag("Enemy"))
            rb.angularVelocity = pastVelocity;
    }
    public SpinningTopHealthPlayer GetHealthPlayer() => _health;
}