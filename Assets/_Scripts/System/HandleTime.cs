using System;
using UnityEngine;

public class HandleTime : MonoBehaviour
{
    private void OnEnable()
    {
        HandleGameState.OnGameStateChanged += HandleGameState_OnGameStateChanged;
        PlayVideo.OnVideoFinished += PlayVideo_OnVideoFinished;
    }

    private void OnDisable()
    {
        HandleGameState.OnGameStateChanged -= HandleGameState_OnGameStateChanged;
        PlayVideo.OnVideoFinished -= PlayVideo_OnVideoFinished;
    }

    private void PlayVideo_OnVideoFinished()
    {
        PauseTime(false);
    }

    private void HandleGameState_OnGameStateChanged(HandleGameState.GameState state)
    {
        switch (state)
        {
            case HandleGameState.GameState.PreGameMenu:
                break;
            case HandleGameState.GameState.Transition:
                break;
            case HandleGameState.GameState.FirstLevel:
                break;
            case HandleGameState.GameState.NextLevel:
                break;
            case HandleGameState.GameState.CutSceneStart:
                PauseTime(true);
                break;
            case HandleGameState.GameState.CutSceneEnd:
                PauseTime(true);
                break;
            case HandleGameState.GameState.LevelStart:
                PauseTime(true);
                break;
            case HandleGameState.GameState.Gameplay:
                PauseTime(false);
                break;
            case HandleGameState.GameState.GamePaused:
                PauseTime(true);
                break;
            case HandleGameState.GameState.LevelEnd:
                SlowTime(0.25f, 2f);
                break;
            case HandleGameState.GameState.ChoosePowerup:
                break;
            case HandleGameState.GameState.BossFight:
                break;
            case HandleGameState.GameState.RunEnd:
                SlowTime(0.25f, 2f);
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
                throw new ArgumentOutOfRangeException(nameof(state), state, null);
        }
    }

    private void PauseTime(bool pause)
    {
        if (pause)
        {
            Time.timeScale = 0f;
            Debug.Log("Time Paused");
        }
        else
        {
            Time.timeScale = 1f;
            Debug.Log("Time Running");
        }
    }

    private void SlowTime(float slowAmount, float duration)
    {
        Time.timeScale -= slowAmount;
        Invoke(nameof(ResetTime), duration);
    }

    private void ResetTime()
    {
        Time.timeScale = 1f;
    }
}
