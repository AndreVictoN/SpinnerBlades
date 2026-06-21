using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image HealthBarImage;

    public void ChangeHealthBar(int CurrentHealth, int FullHealth)
    {
        HealthBarImage.fillAmount = (float) CurrentHealth / FullHealth;
    }

}
