using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using static HandleGameState;

public class BGMManager : MonoBehaviour
{
    private AudioSource _bGMAudioSource;
    public SoundCollection BGMCollection;
    private AudioClip _titleBGMClip;

    // pre-game is title screen bgm, 1-3 is world 1 bgm, 4 is boss 1 bgm.
    private int _LevelIndex = -1;
    private int _lastLevelIndex = -1;
    //private BGMState _worldState;
    private enum BGMState
    {
        PreGame,
        World1,
        Boss1,
        World2,
        Boss2,
        World3,
        Boss3
    }

    public float FadeInDuration = 1.0f;
    public float FadeOutDuration = 1.0f;

    private void Awake()
    {
        _bGMAudioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        //SwapBGM(BGMCollection.FindSoundByName("TitleBGM").AudioClips[0]);
        //_titleBGMClip = BGMCollection.FindSoundByName("TitleBGM").AudioClips[0];
        //StartCoroutine(FadeInBGM(FadeInDuration));
        IncrementLevelIndex();
    }

    private void OnEnable()
    {
        HandleGameState.OnGameStateChanged += HandleGameState_OnGameStateChanged;
        //SignalBossLevel.OnEnterBossLevel += SignalBossLevel_OnEnterBossLevel;
    }

    private void OnDisable()
    {
        HandleGameState.OnGameStateChanged -= HandleGameState_OnGameStateChanged;
        //SignalBossLevel.OnEnterBossLevel -= SignalBossLevel_OnEnterBossLevel;
        ResetLevelIndex();
    }

    private void Update()
    {
        DecideBGMState();
    }

    private void HandleGameState_OnGameStateChanged(HandleGameState.GameState state)
    {
        switch (state)
        {
            case HandleGameState.GameState.PreGameMenu:
                if (_LevelIndex != 0)
                {
                    SetLevelIndex(0);
                }
                break;
            case HandleGameState.GameState.CutSceneStart:
                IncrementLevelIndex();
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
                //StartCoroutine(FadeOutBGM(FadeOutDuration));
                break;
            case HandleGameState.GameState.ChoosePowerup:
                break;
            case HandleGameState.GameState.BossFight:
                break;
            case HandleGameState.GameState.RunEnd:
                //StartCoroutine(FadeOutBGM(FadeOutDuration));
                break;
            case HandleGameState.GameState.XPTally:
                SetLevelIndex(0);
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

    private void DecideBGMState()
    {
        int currentLevel = _LevelIndex;

        if (currentLevel == _lastLevelIndex)
        {
            return;
        }

        _lastLevelIndex = currentLevel;
        Debug.Log($"Level: {currentLevel} | Last Level: {_lastLevelIndex}");


        switch (_LevelIndex)
        {
            case 0:
                UpdateBGMState(BGMState.PreGame);
                break;
            case 1:
                UpdateBGMState(BGMState.World1);
                break;
            case 2:
                UpdateBGMState(BGMState.World1);
                break;
            case 3:
                UpdateBGMState(BGMState.World1);
                break;
            case 4:
                UpdateBGMState(BGMState.Boss1);
                break;
            case 5:
                UpdateBGMState(BGMState.World2);
                break;
            case 6:
                UpdateBGMState(BGMState.World2);
                break;
            case 7:
                UpdateBGMState(BGMState.World2);
                break;
            case 8:
                UpdateBGMState(BGMState.Boss2);
                break;
            default:
                Debug.LogWarning("Invalid Level Index");
                break;
        }
    }

    private void UpdateBGMState(BGMState state)
    {
        switch (state)
        {
            case BGMState.PreGame:
                StartCoroutine(CrossFadeBGM(BGMCollection.FindSoundByName("TitleBGM").AudioClips[0], FadeOutDuration));
                break;
            case BGMState.World1:
                StartCoroutine(CrossFadeBGM(BGMCollection.FindSoundByName("World1BGM").AudioClips[0], FadeOutDuration));
                break;
            case BGMState.Boss1:
                StartCoroutine(CrossFadeBGM(BGMCollection.FindSoundByName("Boss1BGM").AudioClips[0], FadeOutDuration));
                break;
            case BGMState.World2:
                break;
            case BGMState.Boss2:
                break;
            case BGMState.World3:
                break;
            case BGMState.Boss3:
                break;
            default:
                break;
        }
    }

    //private void SignalBossLevel_OnEnterBossLevel()
    //{
    //    StartCoroutine(CrossFadeBGM(BGMCollection.FindSoundByName("Boss1BGM").AudioClips[0], FadeOutDuration));
    //}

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
        if (!_bGMAudioSource.isPlaying)
        {
            yield break;
        }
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

    private void IncrementLevelIndex()
    {
        _LevelIndex++;
        Debug.Log($"Level Index incremented to: {_LevelIndex}");
    }

    private void ResetLevelIndex()
    {
        _LevelIndex = -1;
        Debug.Log($"Level Index reset to: {_LevelIndex}");
    }

    private void SetLevelIndex(int index)
    {
        _LevelIndex = index;
    }
}
