using System;
using UnityEngine;

[CreateAssetMenu(fileName = "MixerLevels", menuName = "Scriptable Objects/Sound/MixerLevelsData")]
public class MixerLevels : ScriptableObject
{
    public float _masterVolume = 1f;
    public float _sfxVolume = 1f;
    public float _bgmVolume = 1f;

    public void SetMasterVolume(float volume)
    {
        _masterVolume = volume;
    }

    public void SetSFXVolume(float volume)
    {
        _sfxVolume = volume;
    }

    public void SetBGMVolume(float volume)
    {
        _bgmVolume = volume;
    }
}
