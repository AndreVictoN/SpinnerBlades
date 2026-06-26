using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using TMPro;
using UnityEngine;
using Utils.Singleton;

public class GameManager : Singleton<GameManager>
{
    public TextMeshProUGUI playerVelocityMeter;
    public TextMeshProUGUI enemyVelocityMeter;
    public GameObject precisionBar;
    public GameObject defeatPanel;
    public GameObject keyMashUI;
    public GameObject winPanel;

    private int _barCount;
    private int _mashCount;
    private bool _showMinigame;
    private bool _minigameRunning;
    private float _velocityToMinigame = 3000;
    private float _initialVelocityToMinigame;

    protected override void Awake()
    {
        base.Awake();

        _barCount = 0;
        _mashCount = 0;

        _showMinigame = false;
        _minigameRunning = false;
        _velocityToMinigame = _initialVelocityToMinigame = 3000;

        keyMashUI.SetActive(false);
        defeatPanel.SetActive(false);
        precisionBar.SetActive(false);

        playerVelocityMeter.text = "Speed: 100%";
        enemyVelocityMeter.text = "Speed: 100%";
    }

    void Update()
    {
        ManageMechanics();
        ManageDefeat();
        UpdateEnemyVelocityMeter();
        UpdatePlayerVelocityMeter();
    }

    private void ManageDefeat()
    {
        if(defeatPanel.activeSelf || winPanel.activeSelf) return;
        
        if(PlayerSingleton.Instance?.top.GetComponent<SpinningTopHealthPlayer>().isDefeated == true)
        {
            precisionBar.SetActive(false);
            keyMashUI.SetActive(false);

            defeatPanel.SetActive(true);
        }
        
        if(EnemySingleton.Instance?.top.GetComponent<SpinningTopHealthEnemy>().isDefeated == true)
        {
            precisionBar.SetActive(false);
            keyMashUI.SetActive(false);

            winPanel.SetActive(true);
        }
    }

    private void ManageMechanics()
    {
        if(PlayerSingleton.Instance?.top.GetComponent<SpinningTopHealthPlayer>().isDefeated == true) return;
        if(EnemySingleton.Instance?.top.GetComponent<SpinningTopHealthEnemy>().isDefeated == true) return;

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
            PlayerSingleton.Instance?.top.GetHealthPlayer().SetCanBeDamaged(false);
            keyMashUI.SetActive(true);
        }
    }

    private void PrecisionBarManagement()
    {
        if (precisionBar.GetComponentInChildren<Bar>().hasToActivate)
        {
            PlayerSingleton.Instance?.top.GetHealthPlayer().SetCanBeDamaged(false);
            precisionBar.SetActive(true);
        }
    }

    private void UpdatePlayerVelocityMeter()
    {
        float currentVelocity = Mathf.Abs(PlayerSingleton.Instance.top.GetRigidBody2D().angularVelocity);
        float maxVelocity = PlayerSingleton.Instance.top.GetInitialMaxSpinVelocity();

        float percentage = Mathf.Clamp01(currentVelocity / maxVelocity);

        if(percentage > 0)
            playerVelocityMeter.text = $"Speed: {percentage * 100f:F0}%";
        else
            playerVelocityMeter.text = $"Speed: 0%";

        if(percentage > 0.75f && percentage <= 1f)
        {
            playerVelocityMeter.color = Color.green;
        }
        else if(percentage > 0.5f && percentage <= 0.75f)
        {
            playerVelocityMeter.color = Color.yellow;
        } else if (percentage > 0.2f && percentage <= 0.5f)
        {
            playerVelocityMeter.color = Color.orange;
        } else
        {
            playerVelocityMeter.color = Color.red;
        }
    }

    private void UpdateEnemyVelocityMeter()
    {
        float currentVelocity = Mathf.Abs(EnemySingleton.Instance.top.GetRigidBody2D().angularVelocity);
        float maxVelocity = EnemySingleton.Instance.top.GetInitialMaxSpinVelocity();

        float percentage = Mathf.Clamp01(currentVelocity / maxVelocity);

        if(percentage > 0)
            enemyVelocityMeter.text = $"Speed: {percentage * 100f:F0}%";
        else
            enemyVelocityMeter.text = $"Speed: 0%";

        if(percentage > 0.7f && percentage <= 1f)
        {
            enemyVelocityMeter.color = Color.green;
        }
        else if(percentage > 0.5f && percentage <= 0.7f)
        {
            enemyVelocityMeter.color = Color.yellow;
        } else if (percentage > 0.2f && percentage <= 0.5f)
        {
            enemyVelocityMeter.color = Color.orange;
        } else
        {
            enemyVelocityMeter.color = Color.red;
        }
    }
    
    public void UpdateVelocityToMinigame(float percentage)
    {
        if (percentage >= 0.3f && percentage <= 0.4f)
        {
            _velocityToMinigame = _initialVelocityToMinigame * 0.54f;
        } else if (percentage < 0.3f)
        {
            _velocityToMinigame = _initialVelocityToMinigame * 0.2f;
        }
    }
}
