using UnityEngine;
using Utils.Singleton;

public class SpinningTopController : Singleton<SpinningTopController>
{
    [SerializeField] private Vector2 _direction;
    [SerializeField] private float _speed;
    [SerializeField]private bool _canMove;

    private Rigidbody2D _rb;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _canMove = true;
    }

    void Start()
    {
        _direction = RandomDirection(true, Vector2.zero);
    }

    void FixedUpdate()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        _rb.linearVelocity = _canMove ? _direction * _speed : Vector2.zero;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag.Equals("Arena"))
        {
            _direction = RandomDirection(false, collision.contacts[0].normal);
        }
    }

    private Vector2 RandomDirection(bool isFirst, Vector2 normal)
    {
        Vector2 newDirection = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;

        if (!isFirst)
        {
            newDirection = Vector2.Reflect(_direction, normal) + Random.insideUnitCircle * 0.2f;
            newDirection.Normalize();
        }

        return newDirection;
    }
}
