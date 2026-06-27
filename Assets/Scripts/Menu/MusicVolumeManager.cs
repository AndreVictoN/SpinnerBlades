using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Utils.Singleton;

public class MusicVolumeManager : Singleton<MusicVolumeManager>
{

    protected override void Awake()
    {
        base.Awake();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Slider slider = FindAnyObjectByType<Slider>();
        if (slider != null)
        {
            slider.value = PlayerPrefs.GetFloat("MusicVolume", 1f);
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void MusicVolume(float value)
    {
        PlayerPrefs.SetFloat("MusicVolume", value);
        AudioSource[] allSources = FindObjectsByType<AudioSource>(FindObjectsInactive.Exclude);
        foreach (AudioSource source in allSources)
        {
            source.volume = value;
        }
    }
}