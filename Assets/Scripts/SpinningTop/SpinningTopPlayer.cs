using TMPro;
using UnityEngine;

public class SpinningTopPlayer : SpinningTopBase
{
    public RuntimeAnimatorController controllerTop1;
    public RuntimeAnimatorController controllerTop2;
    public RuntimeAnimatorController controllerTop3;
    public AudioSource crashSound;

    [SerializeField] private SpinningTopHealthPlayer _health;
    [SerializeField] private TextMeshProUGUI _hitsToDamageText;

    private int _currentTop;
    private float _pastVelocity;
    private int _counterToDamage;
    private float _timerToCountHit;
    private float _baseDamage = 1f ;

    protected override void Awake()
    {
        base.Awake();

        _counterToDamage = 0;
        _baseDamage = 1f;
        SetTopSetup();
    }

    private void SetTopSetup()
    {
        Animator animator = gameObject.GetComponent<Animator>();

        _currentTop = PlayerPrefs.GetInt("SpinningTop");

        if (_currentTop == 1)
        {
            animator.runtimeAnimatorController = controllerTop2;
            
            _hitsToDamageText.gameObject.SetActive(true);
            _timerToCountHit = 0;
            UpdateHitsText();

            maxSpinVelocity *= 0.85f;
            rb.angularDamping *= 0.7f;
        }
        else if (_currentTop == 2)
        {
            animator.runtimeAnimatorController = controllerTop3;

            maxSpinVelocity *= 1.15f;
            rb.angularDamping *= 1.6f;
        }
        else
            animator.runtimeAnimatorController = controllerTop1;
    }

    protected override void Start()
    {
        base.Start();
        _health = GetComponent<SpinningTopHealthPlayer>();
    }

    protected override void Update()
    {
        base.Update();

        if (_health && !defeated && Mathf.Abs(rb.angularVelocity) < minSpinSpeed)
        {
            canMove = false;
            defeated = true;
            _health.TriggerDefeat();
        }

        if (_timerToCountHit > 0)
        {
            _timerToCountHit -= Time.deltaTime;
        }
    }

    protected override void HandleRotation()
    {
        if (rb.angularVelocity < minSpinSpeed)
        {
            rb.angularVelocity = 0;
            canMove = false;
        }
        else
        {
            float spin = Mathf.Clamp01(Mathf.Abs(rb.angularVelocity) / maxSpinVelocity);

            float spinPower = _currentTop switch
            {
                1 => 1.5f,
                2 => 2.5f,
                _ => 2f
            };

            rb.linearVelocity = direction * maxSpeed * spin * spinPower;
        }
    }

    public override void GetImpulse(string impulseColor)
    {
        if (impulseColor.Equals("green"))
            rb.angularVelocity = maxSpinVelocity;
        else if (impulseColor.Equals("yellow"))
            rb.angularVelocity = maxSpinVelocity * 0.75f;
        else if (impulseColor.Equals("orange"))
            rb.angularVelocity = maxSpinVelocity * 0.5f;
        else if (impulseColor.Equals("red"))
            rb.angularVelocity *= 0.9f;
    }

    public override void ChangeMaxSpinVelocity()
    {
        if (_health && !defeated)
        {
            maxSpinVelocity = initialMaxSpinVelocity * _health.GetHealthPercentage();
            rb.angularVelocity = maxSpinVelocity;
        }
    }

    protected override void OnCollisionEnter2D(Collision2D collision)
    {
        base.OnCollisionEnter2D(collision);

        if (collision.gameObject.CompareTag("Arena"))
        {
            if(_currentTop != 1)
            {
                if(_currentTop != 2) rb.angularVelocity *= 0.98f;
                else rb.angularVelocity *= 0.90f;
            }
        }
        else if (collision.gameObject.CompareTag("Enemy"))
        {
            crashSound.Play();
            _pastVelocity = rb.angularVelocity;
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

        int damageToDeal = _health.IsDoubleDamage() ? 2 : 1;

        float damageMultiplier = _currentTop switch
        {
            1 => 0.85f,
            2 => 2f,
            _ => 1f
        };

        float damageToTakeMultiplier = _currentTop switch
        {
            1 => 0.6f,
            2 => 1.7f,
            _ => 1f
        };
        
        if (ratio < 0.75f)
        {
            _health.ReceiveDamage(_baseDamage * damageToTakeMultiplier);

            if(_currentTop == 2) enemyHealth.ReceiveDamage(damageToDeal * 0.4f);
        }
        else if (ratio <= 1.25f)
        {
            if(_currentTop != 1)
                _health.ReceiveDamage(_baseDamage * damageToTakeMultiplier);
            else
                _health.ReceiveDamage(_baseDamage * 0.5f);
            
            DealDamageToEnemy(enemyHealth, damageToDeal, damageMultiplier);
        }
        else
        {
            DealDamageToEnemy(enemyHealth, damageToDeal, damageMultiplier);
        }
    }

    private void DealDamageToEnemy(SpinningTopHealthEnemy enemyHealth, float damageToDeal, float damageMultiplier)
    {
        if(_counterToDamage == 0)
        {
            enemyHealth.ReceiveDamage(damageToDeal * damageMultiplier);
            
            if(_currentTop == 1) 
            {
                if(_timerToCountHit <= 0)
                {
                    _counterToDamage = 2;
                    UpdateHitsText();

                    _timerToCountHit = 1;
                }
            }
        }
        else
        {
            if(_timerToCountHit <= 0)
            {
                _counterToDamage--;
                UpdateHitsText();

                _timerToCountHit = 1;
            }
        }
    }

    protected override void OnCollisionExit2D(Collision2D collision)
    {
        base.OnCollisionExit2D(collision);

        if (collision.gameObject.CompareTag("Enemy"))
            rb.angularVelocity = _pastVelocity;
    }

    private void UpdateHitsText()
    {
        _hitsToDamageText.text = $"Hits To Deal Damage: {_counterToDamage}/2";
    }

    public SpinningTopHealthPlayer GetHealthPlayer() => _health;
}