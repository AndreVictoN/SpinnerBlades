using UnityEngine;
using Utils.Singleton;

public class SpinningTopController : Singleton<SpinningTopController>
{
    [Header("Centripetal Force")]
    [SerializeField] private float _centripetalPullIntensity;
    [SerializeField] private Transform _arenaCenter;

    [Header("Movement")]
    [SerializeField] private Vector2 _direction;
    [SerializeField] private float _maxSpeed;
    [SerializeField] private float _speed;
    [SerializeField] private bool _canMove;

    [Header("Spin")]
    [SerializeField] private float _spinForce;

    [Header("Defeat Condition")]
    [SerializeField] private float _minSpinSpeed = 150f;
    [SerializeField] private SpinningTopHealth _health;
    private bool _defeated = false;

    private Rigidbody2D _rb;
    [SerializeField] private bool _isOnWall;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _isOnWall = false;
        _canMove = true;
    }

    void Start()
    {
        _health = GetComponent<SpinningTopHealth>();

        Vector2 randomDir = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
        _rb.linearVelocity = randomDir * (_maxSpeed * 0.5f);
        _rb.AddTorque(_spinForce, ForceMode2D.Impulse);
    }

    void FixedUpdate()
    {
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
    }

    private void HandleMovement()
    {
        if (!_canMove)
        {
            _rb.linearVelocity = Vector2.zero;
            return;
        }

        float speedFactor = _rb.linearVelocity.magnitude / _maxSpeed;

        Vector2 centerDirection = ((Vector2) _arenaCenter.position - _rb.position).normalized;
        Vector2 tangent = Vector2.Perpendicular(centerDirection).normalized;

        Vector2 cenripetalForce = (tangent + centerDirection * 0.2f).normalized;
        _rb.AddForce(cenripetalForce * _centripetalPullIntensity * (0.5f + speedFactor));
        
        _rb.AddForce(_direction * _speed);
        
        CheckSpeed();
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
            _isOnWall = true;
            _direction = RandomDirection(false, collision.contacts[0].normal);

            float impactSpeed = _rb.linearVelocity.magnitude;
            _rb.linearVelocity = _direction * Mathf.Max(impactSpeed, _maxSpeed * 0.5f);
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Arena"))
        {
            _isOnWall = false;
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
}