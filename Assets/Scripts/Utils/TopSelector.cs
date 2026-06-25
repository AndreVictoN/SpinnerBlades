using UnityEngine;

public class TopSelector : MonoBehaviour
{
    void Awake()
    {
        PlayerPrefs.SetInt("SpinningTop", 0);
    }

    public void SetSpinningTop(int top)
    {
        PlayerPrefs.SetInt("SpinningTop", top);
    }
}
