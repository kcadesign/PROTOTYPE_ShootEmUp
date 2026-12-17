using System.Collections;
using UnityEngine;

public class BGMManager : MonoBehaviour
{
    private AudioSource _bGMAudioSource;
    public SoundCollection BGMCollection;
    public float FadeInDuration = 1.0f;
    public float FadeOutDuration = 1.0f;

    private void Awake()
    {
        _bGMAudioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        StartCoroutine(FadeInBGM(FadeInDuration));
    }

    private void OnEnable()
    {
        HandleGameState.OnGameStateChanged += HandleGameState_OnGameStateChanged;
    }

    private void OnDisable()
    {
        HandleGameState.OnGameStateChanged -= HandleGameState_OnGameStateChanged;
    }

    private void HandleGameState_OnGameStateChanged(HandleGameState.GameState state)
    {
        switch (state)
        {
            case HandleGameState.GameState.PreGameMenu:
                if (_bGMAudioSource != null && !_bGMAudioSource.isPlaying)
                {
                    StartCoroutine(CrossFadeBGM(BGMCollection.FindSoundByName("TitleBGM").AudioClips[0], FadeInDuration));
                }
                break;
            case HandleGameState.GameState.Transition:
                break;
            case HandleGameState.GameState.Gameplay:
                break;
            case HandleGameState.GameState.LevelStart:
                StartCoroutine(CrossFadeBGM(BGMCollection.FindSoundByName("World1BGM").AudioClips[0], FadeOutDuration));
                break;
            case HandleGameState.GameState.GamePaused:
                break;
            case HandleGameState.GameState.Shop:
                break;
            case HandleGameState.GameState.LevelEnd:
                StartCoroutine(FadeOutBGM(FadeOutDuration));
                break;
            case HandleGameState.GameState.ChoosePowerup:
                break;
            case HandleGameState.GameState.BossFight:
                break;
            case HandleGameState.GameState.RunEnd:
                StartCoroutine(FadeOutBGM(FadeOutDuration));
                break;
            case HandleGameState.GameState.XPTally:
                break;
            case HandleGameState.GameState.GameRestart:
                break;
            case HandleGameState.GameState.GameFinished:
                break;
            case HandleGameState.GameState.Credits:
                break;
            default:
                break;
        }

    }

    private IEnumerator CrossFadeBGM(AudioClip newClip, float fadeDuration)
    {
        yield return StartCoroutine(FadeOutBGM(fadeDuration));
        while (_bGMAudioSource.isPlaying)
        {
            yield return null;
        }
        SwapBGM(newClip);
        yield return StartCoroutine(FadeInBGM(fadeDuration));
    }

    private void SwapBGM(AudioClip newClip) => _bGMAudioSource.clip = newClip;

    private IEnumerator FadeInBGM(float fadeDuration)
    {
        float startVolume = 0.0f;
        _bGMAudioSource.volume = startVolume;
        _bGMAudioSource.Play();
        while (_bGMAudioSource.volume < 1.0f)
        {
            _bGMAudioSource.volume += Time.unscaledDeltaTime / fadeDuration;
            yield return null;
        }
        _bGMAudioSource.volume = 1.0f;
    }

    private IEnumerator FadeOutBGM(float fadeDuration)
    {
        float startVolume = _bGMAudioSource.volume;
        while (_bGMAudioSource.volume > 0.0f)
        {
            _bGMAudioSource.volume -= Time.unscaledDeltaTime / fadeDuration;
            yield return null;
        }
        _bGMAudioSource.Stop();
        _bGMAudioSource.volume = startVolume; // Reset volume for next time
    }


}
