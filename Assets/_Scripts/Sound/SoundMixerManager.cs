using UnityEngine;
using UnityEngine.Audio;

public class SoundMixerManager : MonoBehaviour
{
    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private MixerLevels _mixerLevelsData;

    private void OnEnable()
    {
        SettingsMenuUI.OnMasterVolumeChanged += SettingsMenuUI_OnMasterVolumeChanged;
        SettingsMenuUI.OnSFXVolumeChanged += SoundSettingsUI_OnSFXVolumeChanged;
        SettingsMenuUI.OnBGMVolumeChanged += SoundSettingsUI_OnBGMVolumeChanged;
    }

    private void OnDisable()
    {
        SettingsMenuUI.OnMasterVolumeChanged -= SettingsMenuUI_OnMasterVolumeChanged;
        SettingsMenuUI.OnSFXVolumeChanged -= SoundSettingsUI_OnSFXVolumeChanged;
        SettingsMenuUI.OnBGMVolumeChanged -= SoundSettingsUI_OnBGMVolumeChanged;
    }

    private void SettingsMenuUI_OnMasterVolumeChanged(float volume)
    {
        SetMasterVolume(volume);
    }

    private void SoundSettingsUI_OnSFXVolumeChanged(float volume)
    {
        SetSFXVolume(volume);
    }

    private void SoundSettingsUI_OnBGMVolumeChanged(float volume)
    {
        SetBGMVolume(volume);
    }

    public void SetMasterVolume(float volume)
    {
        Debug.Log($"Setting Master Volume to: {volume}");
        _audioMixer.SetFloat("MasterVolume", Mathf.Log10(volume) * 20);
        _mixerLevelsData.SetMasterVolume(volume);
    }

    public void SetSFXVolume(float volume)
    {
        Debug.Log($"Setting SFX Volume to: {volume}");
        _audioMixer.SetFloat("SFXVolume", Mathf.Log10(volume) * 20);
        _mixerLevelsData.SetSFXVolume(volume);
    }

    public void SetBGMVolume(float volume)
    {
        Debug.Log($"Setting BGM Volume to: {volume}");
        _audioMixer.SetFloat("BGMVolume", Mathf.Log10(volume) * 20);
        _mixerLevelsData.SetBGMVolume(volume);
    }

    private void SaveVolumeToPrefs()
    {
    }

    private void LoadVolumeFromPrefs()
    {
    }
}
