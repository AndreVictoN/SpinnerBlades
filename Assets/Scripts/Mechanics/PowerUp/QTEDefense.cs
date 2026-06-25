using System.Collections;
using UnityEngine;

public class QTEDefense : QTETimingBase
{
    [Header("Config")]
    public float invulnerabilityDuration = 4f;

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
            health.StartCoroutine(InvulnerabilityRoutine(health));

        Debug.Log("QTE Defense: SUCCESS - invulnerable for 4s!");
    }

    protected override void OnFail()
    {
        keyPrompt.SetActive(false);
        Debug.Log("QTE Defense: FAILED.");
    }

    private IEnumerator InvulnerabilityRoutine(SpinningTopHealthBase health)
    {
        health.SetCanBeDamaged(false);
        yield return new WaitForSeconds(invulnerabilityDuration);
        health.SetCanBeDamaged(true);
    }
}