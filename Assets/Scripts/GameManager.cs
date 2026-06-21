using UnityEngine;
using Utils.Singleton;

public class GameManager : Singleton<GameManager>
{
    public GameObject precisionBar;

    protected override void Awake()
    {
        base.Awake();

        if(precisionBar.activeSelf)
            precisionBar.SetActive(false);
    }

    void Update()
    {
        PrecisionBarManagement();
    }

    private void PrecisionBarManagement()
    {
        if (SpinningTopController.Instance?.GetRigidBody2D().angularVelocity <= 1500 && !precisionBar.activeSelf && precisionBar.GetComponentInChildren<Bar>().hasToActivate)
        {
            ShowPrecisionBar(true);
        } else if (SpinningTopController.Instance?.GetRigidBody2D().angularVelocity >= 1500 && !precisionBar.activeSelf && !precisionBar.GetComponentInChildren<Bar>().hasToActivate)
        {
            precisionBar.GetComponentInChildren<Bar>().hasToActivate = true;
        }
    }

    private void ShowPrecisionBar(bool active)
    {
        if(precisionBar)
        {
            precisionBar.SetActive(active);
        }
    }
}
