using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class KeyMash : MonoBehaviour
{
    public float timerInSeconds;
    public bool hasToActivate = true;
    public TextMeshProUGUI counterText;

    [SerializeField] private int _clicksNumber;
    private float _currentTimerSeconds;

    void Start()
    {
        hasToActivate = true;
        _currentTimerSeconds = timerInSeconds;
    }

    void OnEnable()
    {
        _clicksNumber = 0;
        counterText.text = "0";
        _currentTimerSeconds = timerInSeconds;
    }

    void Update()
    {
        if (!gameObject.activeInHierarchy)
            return;

        if (InputSystem.actions.FindAction("Interact").WasPressedThisFrame())
            _clicksNumber++;

        counterText.text = _clicksNumber.ToString();
        
        ManageMinigameEnd();
    }

    private void ManageMinigameEnd()
    {
        _currentTimerSeconds -= Time.deltaTime;
        
        if (_clicksNumber >= 20 || _currentTimerSeconds <= 0)
        {
            _currentTimerSeconds = 0;
            
            if (_clicksNumber >= 20)
                CloseMashUI("green");
            else if (_clicksNumber >= 15 && _clicksNumber < 20)
                CloseMashUI("yellow");
            else if (_clicksNumber >= 5 && _clicksNumber < 15)
                CloseMashUI("orange");
            else
                CloseMashUI("red");
        }
    }

    private void CloseMashUI(string impulseColor)
    {
        PlayerSingleton.Instance?.top.GetImpulse(impulseColor);
        PlayerSingleton.Instance?.top.GetHealthPlayer().SetCanBeDamaged(true);

        hasToActivate = false;
        gameObject.SetActive(false);
    }
}
