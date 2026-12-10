using UnityEngine;
using UnityEngine.Audio;

[System.Serializable]
public class Sound
{
    public string Name;
    public AudioClip[] AudioClips;

    public AudioMixerGroup AudioMixerGroup;

    [Header("Settings")]
    [Range(0f, 1f)]
    public float Volume = 1f;
    public bool RandomizePitch = false;
    [Range(0.1f, 3f)]
    public float Pitch = 1f;
    public float SpatialBlend = 0f;
    public bool Loop;

}
