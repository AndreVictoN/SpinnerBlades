using UnityEngine;
using UnityEngine.InputSystem;

public abstract class QTETimingBase : MonoBehaviour
{
    [Header("Timing")]
    public float totalDuration = 5f;
    public float successWindowSize = 4f;

    [Header("Randomization")]
    public float minTriggerTime = 1f;
    public float maxTriggerTime = 3f;

    [Header("Interval between cycles")]
    public float minInterval = 3f;
    public float maxInterval = 7f;

    [Header("Input")]
    public Key triggerKey;

    protected float _elapsed;
    protected float _triggerTime;
    protected bool _resolved;
    protected bool _windowOpen;

    private float _intervalTimer;
    private bool _waiting;

    protected virtual void OnEnable()
    {
        StartCycle();
    }

    private void StartCycle()
    {
        _elapsed = 0f;
        _resolved = false;
        _windowOpen = false;
        _waiting = false;
        _triggerTime = Random.Range(minTriggerTime, maxTriggerTime);
    }

    private void StartWaiting()
    {
        _waiting = true;
        _intervalTimer = Random.Range(minInterval, maxInterval);
        UpdateVisual(false); 
    }

    protected virtual void Update()
    {
        if(PlayerSingleton.Instance.top.GetComponent<SpinningTopHealthPlayer>().isDefeated || EnemySingleton.Instance.top.GetComponent<SpinningTopHealthEnemy>().isDefeated)
            return;
        
        if((triggerKey == Key.R && PlayerPrefs.GetInt("SpinningTop") == 1)
            || (triggerKey == Key.Q && PlayerPrefs.GetInt("SpinningTop") == 2)) return;

        if (_waiting)
        {
            _intervalTimer -= Time.deltaTime;
            if (_intervalTimer <= 0f)
                StartCycle();
            return;
        }

        _elapsed += Time.deltaTime;

        if (!_windowOpen && _elapsed >= _triggerTime)
            _windowOpen = true;

        if (_windowOpen && _elapsed >= _triggerTime + successWindowSize)
        {
            Resolve(false);
            return;
        }

        if (_elapsed >= totalDuration)
        {
            Resolve(false);
            return;
        }

        UpdateVisual(_windowOpen);

        if (Keyboard.current[triggerKey].wasPressedThisFrame)
            Resolve(_windowOpen);
    }

    protected abstract void UpdateVisual(bool windowOpen);
    protected abstract void OnSuccess();
    protected abstract void OnFail();

    protected void Resolve(bool success)
    {
        _resolved = true;
        _windowOpen = false;
        if (success) OnSuccess();
        else OnFail();
        StartWaiting();
    }
}