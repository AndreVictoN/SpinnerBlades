using UnityEngine;
using DG.Tweening;
using System.Collections;
using UnityEngine.InputSystem;

public class Bar : MonoBehaviour
{
    public Transform[] points;
    public bool hasToActivate = true;

    private Tween _currentTween = null;
    private Transform _currentTarget;
    private string _impulseColor;
    private int _currentIndex;

    void Start()
    {
        hasToActivate = true;

        if (points.Length > 0)
        {
            _currentIndex = 0;
            _currentTarget = points[_currentIndex];
        }
    }

    void Update()
    {
        Move();

        if(InputSystem.actions.FindAction("Act").WasPressedThisFrame())
            CloseBar();
    }

    private void CloseBar()
    {
        if(_currentTween != null)
            _currentTween.Kill();

        _currentTween = null;

        SpinningTopController.Instance?.GetImpulse(_impulseColor);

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
}
