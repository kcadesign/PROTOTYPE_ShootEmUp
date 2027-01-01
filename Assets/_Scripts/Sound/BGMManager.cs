using System.Collections;
using UnityEngine;
using static HandleGameState;

public class BGMManager : MonoBehaviour
{
    private AudioSource _bGMAudioSource;
    public SoundCollection BGMCollection;
    private AudioClip _titleBGMClip;

    public float FadeInDuration = 1.0f;
    public float FadeOutDuration = 1.0f;

    private void Awake()
    {
        _bGMAudioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        SwapBGM(BGMCollection.FindSoundByName("TitleBGM").AudioClips[0]);
        _titleBGMClip = BGMCollection.FindSoundByName("TitleBGM").AudioClips[0];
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
                if (_bGMAudioSource.clip == _titleBGMClip)
                {
                    return;
                }
                else
                {
                    StartCoroutine(CrossFadeBGM(BGMCollection.FindSoundByName("TitleBGM").AudioClips[0], FadeOutDuration));
                }
                break;
            case HandleGameState.GameState.Transition:
                break;
            case GameState.FirstLevel:
                break;
            case GameState.NextLevel:
                break;

            case HandleGameState.GameState.CutSceneStart:
                StartCoroutine(CrossFadeBGM(BGMCollection.FindSoundByName("World1BGM").AudioClips[0], FadeOutDuration));
                break;
            case HandleGameState.GameState.CutSceneEnd:
                break;
            case HandleGameState.GameState.Gameplay:
                break;
            case HandleGameState.GameState.LevelStart:
                break;
            case HandleGameState.GameState.GamePaused:
                break;
            case HandleGameState.GameState.LevelEnd:
                StartCoroutine(FadeOutBGM(FadeOutDuration));
                break;
            case HandleGameState.GameState.ChoosePowerup:
                break;
            case HandleGameState.GameState.BossFight:
                StartCoroutine(CrossFadeBGM(BGMCollection.FindSoundByName("Boss1BGM").AudioClips[0], FadeOutDuration));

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
        Debug.Log("BGM fade in STARTED");
        _bGMAudioSource.volume = 0f;
        _bGMAudioSource.Play();
        while (_bGMAudioSource.volume < 1.0f)
        {
            _bGMAudioSource.volume += Time.unscaledDeltaTime / fadeDuration;
            yield return null;
        }
        _bGMAudioSource.volume = 1.0f;
        Debug.Log("BGM fade in FINISHED");
    }

    private IEnumerator FadeOutBGM(float fadeDuration)
    {
        Debug.Log("BGM fade out STARTED");
        _bGMAudioSource.volume = 1f;
        while (_bGMAudioSource.volume > 0.0f)
        {
            _bGMAudioSource.volume -= Time.unscaledDeltaTime / fadeDuration;
            yield return null;
        }
        _bGMAudioSource.Stop();
        _bGMAudioSource.volume = 1f;
        Debug.Log("BGM fade out FINISHED");
    }

    private bool CheckBGMPlaying()
    {
        if (_bGMAudioSource.isPlaying)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private AudioClip GetCurrentClip()
    {
        _titleBGMClip = _bGMAudioSource.clip;
        return _titleBGMClip;
    }
}
