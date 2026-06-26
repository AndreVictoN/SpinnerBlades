using UnityEngine;
using DG.Tweening;

public abstract class SpinningTopBase : MonoBehaviour
{
    [Header("Centripetal Force")]
    [SerializeField] protected float centripetalPullIntensity;
    [SerializeField] protected Transform arenaCenter;
    public float timerToStayOnBorder;

    [Header("Movement")]
    [SerializeField] protected bool canMove = true;
    [SerializeField] protected Vector2 direction;
    [SerializeField] protected float maxSpeed;

    [Header("Spin")]
    [SerializeField] protected float minSpinSpeed = 150f;
    [SerializeField] protected float maxSpinVelocity;

    [Header("Defeat Condition")]
    protected float initialMaxSpinVelocity;
    public bool defeated = false;

    protected Rigidbody2D rb;
    protected Tween currentTween;
    protected float currentTimerToStayOnBorder;

    protected virtual void Awake()
    {
        currentTimerToStayOnBorder = timerToStayOnBorder;
        initialMaxSpinVelocity = maxSpinVelocity;
        rb = GetComponent<Rigidbody2D>();
        minSpinSpeed = 150f;
        currentTween = null;
        canMove = true;
    }

    protected virtual void Start()
    {
        direction = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
        rb.linearVelocity = direction * maxSpeed;

        rb.angularVelocity = maxSpinVelocity;
    }

    protected virtual void FixedUpdate()
    {
        HandleRotation();
        HandleMovement();
    }

    protected virtual void Update()
    {
        Debug.DrawRay(
            transform.position,
            rb.linearVelocity.normalized,
            Color.red
        );

        if(currentTimerToStayOnBorder <= 0 && canMove && currentTween == null)
            currentTween = transform.DOMove(arenaCenter.position, 0.5f).OnComplete(() => {currentTween = null; rb.linearVelocity *= -1;});

        if(defeated && canMove)
            canMove = false;
    }

    public abstract void ChangeMaxSpinVelocity();

    protected virtual void HandleRotation()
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

    protected virtual void HandleMovement()
    {
        if (!canMove)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        AddCentripetalForce();
        CheckSpeed();
    }

    protected virtual void AddCentripetalForce()
    {
        float speedFactor = rb.linearVelocity.magnitude / maxSpeed;

        Vector2 centerDirection = ((Vector2) arenaCenter.position - rb.position).normalized;
        Vector2 tangent = Vector2.Perpendicular(centerDirection).normalized;

        Vector2 centripetalForce = (tangent + centerDirection * 0.2f).normalized;
        rb.AddForce(centripetalForce * centripetalPullIntensity * (0.5f + speedFactor));
    }

    protected virtual void CheckSpeed()
    {
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }

    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Arena"))
        {
            direction = RandomDirection(false, collision.contacts[0].normal);

            float impactSpeed = rb.linearVelocity.magnitude;
            rb.linearVelocity = direction * Mathf.Max(impactSpeed, maxSpeed * 0.5f);
        }
    }

    protected virtual void OnCollisionStay2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Arena"))
        {
            currentTimerToStayOnBorder -= Time.deltaTime;
        }
    }

    protected virtual void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Arena"))
        {
            currentTimerToStayOnBorder = timerToStayOnBorder;
        }
    }

    protected virtual Vector2 RandomDirection(bool isFirst, Vector2 normal)
    {
        if (isFirst)
        {
            return new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
        }

        Vector2 newDirection = Vector2.Reflect(direction, normal) + Random.insideUnitCircle;

        if (Vector2.Dot(newDirection, normal) <= 0.1f)
        {
            newDirection += normal * 0.5f; 
        }

        return newDirection.normalized;
    }

    public Rigidbody2D GetRigidBody2D() => rb;
    public virtual void GetImpulse(string impulseType){}
    public float GetMaxSpinVelocity() => maxSpinVelocity;
    public float GetInitialMaxSpinVelocity() => initialMaxSpinVelocity;
}
