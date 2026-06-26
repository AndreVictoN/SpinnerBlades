using System.Collections;
using UnityEngine;

public class QTEAttack : QTETimingBase
{
    [Header("Configuration")]
    public float doubleDamageDuration = 6f;

    [SerializeField] private GameObject keyPrompt;

    protected override void OnEnable()
    {
        base.OnEnable();
        keyPrompt.SetActive(false);
    }

    protected override void UpdateVisual(bool windowOpen)
    {
        keyPrompt.SetActive(windowOpen);
    }

    protected override void OnSuccess()
    {
        var health = PlayerSingleton.Instance?.top.GetHealthPlayer();
        if (health != null)
            health.StartCoroutine(DoubleDamageRoutine(health));
    }

    protected override void OnFail()
    {
        keyPrompt.SetActive(false);
    }

    private IEnumerator DoubleDamageRoutine(SpinningTopHealthBase health)
    {
        health.SetDoubleDamage(true);
        yield return new WaitForSeconds(doubleDamageDuration);
        health.SetDoubleDamage(false);
    }
}