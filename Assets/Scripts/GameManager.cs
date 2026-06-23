using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using TMPro;
using UnityEngine;
using Utils.Singleton;

public class GameManager : Singleton<GameManager>
{
    public TextMeshProUGUI velocityMeter;
    public GameObject precisionBar;
    public GameObject defeatPanel;
    public GameObject keyMashUI;

    private int _barCount;
    private int _mashCount;
    private bool _showMinigame;
    private bool _minigameRunning;
    private float _velocityToMinigame = 1500;
    private float _initialVelocityToMinigame;

    protected override void Awake()
    {
        base.Awake();

        _barCount = 0;
        _mashCount = 0;

        _showMinigame = false;
        _minigameRunning = false;
        _velocityToMinigame = _initialVelocityToMinigame = 1500;

        keyMashUI.SetActive(false);
        defeatPanel.SetActive(false);
        precisionBar.SetActive(false);

        velocityMeter.text = "Speed: 100%";
    }

    void Update()
    {
        ManageMechanics();
        ManageDefeat();
        UpdateVelocityMeter();
    }

    private void ManageDefeat()
    {
        if(defeatPanel.activeSelf) return;
        
        if(PlayerSingleton.Instance?.top.GetComponent<SpinningTopHealth>().isDefeated == true)
            defeatPanel.SetActive(true);
    }

    private void ManageMechanics()
    {
        if (PlayerSingleton.Instance?.top.GetRigidBody2D().angularVelocity < _velocityToMinigame)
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

    private void UpdateVelocityMeter()
    {
        float currentVelocity = Mathf.Abs(PlayerSingleton.Instance.top.GetRigidBody2D().angularVelocity);
        float maxVelocity = PlayerSingleton.Instance.top.GetInitialMaxSpinVelocity();

        float percentage = Mathf.Clamp01(currentVelocity / maxVelocity);

        if(percentage > 0)
            velocityMeter.text = $"Speed: {percentage * 100f:F0}%";
        else
            velocityMeter.text = $"Speed: 0%";

        if(percentage > 0.75f && percentage <= 1f)
        {
            velocityMeter.color = Color.green;
        }
        else if(percentage > 0.5f && percentage <= 0.75f)
        {
            velocityMeter.color = Color.yellow;
        } else if (percentage > 0.2f && percentage <= 0.5f)
        {
            velocityMeter.color = Color.orange;
        } else
        {
            velocityMeter.color = Color.red;
        }
    }
    
    public void UpdateVelocityToMinigame(float percentage)
    {
        if (percentage >= 0.3f && percentage <= 0.4f)
        {
            _velocityToMinigame = _initialVelocityToMinigame * 0.4f;
        } else if (percentage < 0.3f)
        {
            _velocityToMinigame = _initialVelocityToMinigame * 0.33f;
        }
    }
}
