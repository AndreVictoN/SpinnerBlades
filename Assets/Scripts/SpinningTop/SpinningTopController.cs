using DG.Tweening;
using UnityEngine;
using Utils.Singleton;

public class SpinningTopController : Singleton<SpinningTopController>
{
    [Header("Centripetal Force")]
    [SerializeField] private float _centripetalPullIntensity;
    [SerializeField] private Transform _arenaCenter;
    public float timerToStayOnBorder;

    [Header("Movement")]
    [SerializeField] private Vector2 _direction;
    [SerializeField] private float _maxSpeed;
    [SerializeField] private bool _canMove;

    [Header("Spin")]
    [SerializeField] private float _maxSpinVelocity;

    [Header("Defeat Condition")]
    [SerializeField] private float _minSpinSpeed = 150f;
    [SerializeField] private SpinningTopHealth _health;
    private bool _defeated = false;

    private Rigidbody2D _rb;
    private Tween _currentTween;
    private float _currentTimerToStayOnBorder;
    //[SerializeField] private bool _isOnWall;

    protected override void Awake()
    {
        base.Awake();

        _currentTimerToStayOnBorder = timerToStayOnBorder;
        _rb = GetComponent<Rigidbody2D>();
        //_isOnWall = false;
        _currentTween = null;
        _canMove = true;
    }

    void Start()
    {
        _health = GetComponent<SpinningTopHealth>();
        
        _direction = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
        _rb.linearVelocity = _direction * _maxSpeed;

        _rb.angularVelocity = _maxSpinVelocity;
    }

    void FixedUpdate()
    {
        //Debug.Log(_rb.angularVelocity + "Speed: " + _rb.linearVelocity.magnitude);

        HandleRotation();
        HandleMovement();
    }

    void Update()
    {
        Debug.DrawRay(
            transform.position,
            _rb.linearVelocity.normalized,
            Color.red
        );

        if (_health != null && !_defeated && Mathf.Abs(_rb.angularVelocity) < _minSpinSpeed)
        {
            _defeated = true;
            _health.TriggerDefeat();
        }
        
        if(_currentTimerToStayOnBorder <= 0 && _canMove && _currentTween == null)
        {
            _currentTween = transform.DOMove(_arenaCenter.position, 0.5f).OnComplete(() => {_currentTween = null; _rb.linearVelocity *= -1;});
        }
    }

    private void HandleRotation()
    {
        if (_rb.angularVelocity < 150)
        {
            _rb.angularVelocity = 0;
            _canMove = false;
        } else
        {
            float spin = Mathf.Clamp01(Mathf.Abs(_rb.angularVelocity) / _maxSpinVelocity);

            _rb.linearVelocity = _direction * _maxSpeed * spin * 2;
        }
    }

    private void HandleMovement()
    {
        if (!_canMove)
        {
            _rb.linearVelocity = Vector2.zero;
            return;
        }

        AddCentripetalForce();
        CheckSpeed();
    }

    private void AddCentripetalForce()
    {
        float speedFactor = _rb.linearVelocity.magnitude / _maxSpeed;

        Vector2 centerDirection = ((Vector2) _arenaCenter.position - _rb.position).normalized;
        Vector2 tangent = Vector2.Perpendicular(centerDirection).normalized;

        Vector2 centripetalForce = (tangent + centerDirection * 0.2f).normalized;
        _rb.AddForce(centripetalForce * _centripetalPullIntensity * (0.5f + speedFactor));
    }

    private void CheckSpeed()
    {
        if (_rb.linearVelocity.magnitude > _maxSpeed)
        {
            _rb.linearVelocity = _rb.linearVelocity.normalized * _maxSpeed;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Arena"))
        {
            //_isOnWall = true;
            _direction = RandomDirection(false, collision.contacts[0].normal);

            float impactSpeed = _rb.linearVelocity.magnitude;
            _rb.linearVelocity = _direction * Mathf.Max(impactSpeed, _maxSpeed * 0.5f);

            _rb.angularVelocity *= 0.98f;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Arena"))
        {
            _currentTimerToStayOnBorder -= Time.deltaTime;
            Debug.Log(_currentTimerToStayOnBorder);
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Arena"))
        {
            _currentTimerToStayOnBorder = timerToStayOnBorder;
            //_isOnWall = false;
        }
    }

    private Vector2 RandomDirection(bool isFirst, Vector2 normal)
    {
        if (isFirst)
        {
            return new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
        }

        Vector2 newDirection = Vector2.Reflect(_direction, normal) + Random.insideUnitCircle;

        if (Vector2.Dot(newDirection, normal) <= 0.1f)
        {
            newDirection += normal * 0.5f; 
        }

        return newDirection.normalized;
    }

    public void GetImpulse(string impulseColor)
    {
        if (impulseColor.Equals("green"))
        {
            _rb.angularVelocity = _maxSpinVelocity;
        } else if (impulseColor.Equals("yellow"))
        {
            _rb.angularVelocity = _maxSpinVelocity * 0.75f;
        } else if (impulseColor.Equals("orange"))
        {
            _rb.angularVelocity = _maxSpinVelocity * 0.5f;
        } else if (impulseColor.Equals("red"))
        {
            _rb.angularVelocity *= 0.9f;
        }
    }

    public Rigidbody2D GetRigidBody2D() => _rb;
}