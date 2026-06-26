using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image _healthBarImage;

    public void ChangeHealthBar(float CurrentHealth, float FullHealth)
    {
        _healthBarImage.fillAmount = (float) CurrentHealth / FullHealth;
    }
}
