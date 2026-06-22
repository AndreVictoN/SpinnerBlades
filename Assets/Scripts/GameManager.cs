using UnityEngine;
using Utils.Singleton;

public class GameManager : Singleton<GameManager>
{
    public GameObject precisionBar;
    public GameObject keyMashUI;

    private int _barCount;
    private int _mashCount;
    private bool _showMinigame;
    private bool _minigameRunning;

    protected override void Awake()
    {
        base.Awake();

        _barCount = 0;
        _mashCount = 0;

        _showMinigame = false;
        _minigameRunning = false;

        if(precisionBar.activeSelf)
            precisionBar.SetActive(false);

        if(keyMashUI.activeSelf)
            keyMashUI.SetActive(false);
    }

    void Update()
    {
        if (SpinningTopController.Instance?.GetRigidBody2D().angularVelocity <= 1500)
            _showMinigame = true;
        else
        {
            _showMinigame = false;
            _minigameRunning = false;

            precisionBar.GetComponentInChildren<Bar>().hasToActivate = true;
            keyMashUI.GetComponentInChildren<KeyMash>().hasToActivate = true;
        }

        if (_showMinigame && !_minigameRunning && !keyMashUI.activeSelf && !precisionBar.activeSelf)
        {
            _minigameRunning = true;

            int num = Random.Range(1, 3);

            if(num == 1)
            {
                if (_barCount <= 3 + _mashCount)
                {
                    _barCount++;
                    PrecisionBarManagement();
                }
                else
                    KeyMashManagement();
            }
            else
            {
                if (_mashCount <= 3 + _barCount)
                {
                    _mashCount++;
                    KeyMashManagement();
                }
                else
                    PrecisionBarManagement();
            }
        }
    }

    private void KeyMashManagement()
    {
        if (keyMashUI.GetComponentInChildren<KeyMash>().hasToActivate)
        {
            keyMashUI.SetActive(true);
        }
    }

    private void PrecisionBarManagement()
    {
        if (precisionBar.GetComponentInChildren<Bar>().hasToActivate)
        {
            precisionBar.SetActive(true);
        }
    }
}
