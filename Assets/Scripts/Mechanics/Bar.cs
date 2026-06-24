using UnityEngine;
using DG.Tweening;
using UnityEngine.InputSystem;

public class Bar : MonoBehaviour
{
    public Transform[] points;
    public float timerInSeconds;
    public bool hasToActivate = true;

    private Tween _currentTween = null;
    private float _currentTimerSeconds;
    private Transform _currentTarget;
    private string _impulseColor;
    private int _currentIndex;

    void Start()
    {
        ResetBarState();
    }

    void OnEnable()
    {
        ResetBarState();
    }

    void Update()
    {
        if (!gameObject.activeInHierarchy)
            return;

        Move();

        _currentTimerSeconds -= Time.deltaTime;
        if(InputSystem.actions.FindAction("Act").WasPressedThisFrame() || _currentTimerSeconds <= 0)
            CloseBar();
    }

    private void ResetBarState()
    {
        _impulseColor = "red";
        _currentTween = null;
        _currentTimerSeconds = timerInSeconds;
        
        if (points.Length > 0)
        {
            _currentIndex = 0;
            _currentTarget = points[_currentIndex];
        }
    }

    private void CloseBar()
    {
        if (!hasToActivate)
            return;

        if(_currentTween != null)
            _currentTween.Kill();

        _currentTween = null;

        PlayerSingleton.Instance?.top.GetImpulse(_impulseColor);
        PlayerSingleton.Instance?.top.GetHealthPlayer().SetCanBeDamaged(true);

        hasToActivate = false;
        gameObject.transform.parent.gameObject.SetActive(false);
    }

    private void Move()
    {
        if(_currentTween == null)
            _currentTween = transform.DOMoveX(_currentTarget.transform.position.x, 1.5f).SetEase(Ease.InOutQuart).OnComplete(ChangePoint);
    }

    private void ChangePoint()
    {
        _currentTween = null;

        if(_currentIndex == 0) _currentIndex = 1;
        else _currentIndex = 0;

        _currentTarget = points[_currentIndex];
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        _impulseColor = collision.gameObject.name.Replace("Area", "");
    }

    void OnDisable()
    {
        _currentTween?.Kill();
        _currentTween = null;
    }
}
