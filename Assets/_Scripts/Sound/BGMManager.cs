using System.Collections;
using UnityEngine;

public class BGMManager : MonoBehaviour
{
    private AudioSource _bGMAudioSource;
    public float FadeDuration = 1.0f;

    private void Awake()
    {
        _bGMAudioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        StartCoroutine(FadeInBGM(_bGMAudioSource, FadeDuration));
    }

    private IEnumerator FadeInBGM(AudioSource audioSource, float fadeDuration)
    {
        float startVolume = 0.0f;
        audioSource.volume = startVolume;
        audioSource.Play();
        while (audioSource.volume < 1.0f)
        {
            audioSource.volume += Time.deltaTime / fadeDuration;
            yield return null;
        }
        audioSource.volume = 1.0f;
    }


}
