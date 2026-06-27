using UnityEngine;

public class MusicLoader : MonoBehaviour
{
    private void Start()
    {
        float savedVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        GetComponent<AudioSource>().volume = savedVolume;
    }
}