using System;
using UnityEngine;

public class HandleGameState : MonoBehaviour
{
    public static event Action<GameState> OnGameStateChanged;

    public GameState State;

    public enum GameState
    {
        PreGameMenu,
        Transition,
        FirstLevel,
        NextLevel,
        CutSceneStart,
        CutSceneEnd,
        Gameplay,
        LevelStart,
        GamePaused,
        LevelEnd,
        ChoosePowerup,
        BossFight,
        RunEnd,
        XPTally,
        GameRestart,
        GameFinished,
        Credits,
    }

    private void Start()
    {
        UpdateGameState(GameState.PreGameMenu);
    }

    private void OnEnable()
    {
        MainMenuUI.OnStartGameButtonPressed += MainMenuUI_OnStartGameButtonPressed;
        LevelEnd.OnPlayerEnterLevelEnd += LevelEnd_OnPlayerEnterLevelEnd;
        //SceneController.OnLevelLoaded += SceneController_OnLevelLoaded;
        SignalBossLevel.OnEnterBossLevel += SignalBossLevel_OnEnterBossLevel;
        PauseMenuUI.OnPauseMainMenuButtonPressed += PauseMenuUI_OnPauseMainMenuButtonPressed;
        BoonChoiceUI.OnCardSelected += BoonChoiceUI_OnCardSelected;
        BoonChoiceUI.OnSkipChoice += BoonChoiceUI_OnSkipChoice;
        HandleDeath.OnBossDeath += HandleDeath_OnBossDeath;
        SignalDemoEnd.OnEnterDemoEnd += SignalDemoEnd_OnEnterDemoEnd;
        SignalDemoEnd.OnExitDemoEnd += SignalDemoEnd_OnExitDemoEnd;
        HandlePlayerDeath.OnPlayerDeath += HandlePlayerDeath_OnPlayerDeath;
        RunEndMenuUI.OnMainMenuButtonPressed += RunEndMenuUI_OnMainMenuButtonPressed;
        RunEndMenuUI.OnRetryButtonPressed += RunEndMenuUI_OnRetryButtonPressed;
        UIController.OnPauseMenuActive += UIController_OnPauseMenuActive;
        DemoEndMenuUI.OnDemoEndMainMenuButtonPressed += DemoEndMenuUI_OnMainMenuButtonPressed;

        SceneController.OnNoMoreLevels += SceneController_OnNoMoreLevels;

        PlayVideo.OnVideoFinished += PlayVideo_OnVideoFinished;
    }

    private void OnDisable()
    {
        MainMenuUI.OnStartGameButtonPressed -= MainMenuUI_OnStartGameButtonPressed;
        LevelEnd.OnPlayerEnterLevelEnd -= LevelEnd_OnPlayerEnterLevelEnd;
        //SceneController.OnLevelLoaded -= SceneController_OnLevelLoaded;
        SignalBossLevel.OnEnterBossLevel -= SignalBossLevel_OnEnterBossLevel;
        PauseMenuUI.OnPauseMainMenuButtonPressed -= PauseMenuUI_OnPauseMainMenuButtonPressed;
        BoonChoiceUI.OnCardSelected -= BoonChoiceUI_OnCardSelected;
        BoonChoiceUI.OnSkipChoice -= BoonChoiceUI_OnSkipChoice;
        HandleDeath.OnBossDeath -= HandleDeath_OnBossDeath;
        SignalDemoEnd.OnEnterDemoEnd -= SignalDemoEnd_OnEnterDemoEnd;
        SignalDemoEnd.OnExitDemoEnd -= SignalDemoEnd_OnExitDemoEnd;
        HandlePlayerDeath.OnPlayerDeath -= HandlePlayerDeath_OnPlayerDeath;
        RunEndMenuUI.OnMainMenuButtonPressed -= RunEndMenuUI_OnMainMenuButtonPressed;
        RunEndMenuUI.OnRetryButtonPressed -= RunEndMenuUI_OnRetryButtonPressed;
        UIController.OnPauseMenuActive -= UIController_OnPauseMenuActive;
        DemoEndMenuUI.OnDemoEndMainMenuButtonPressed -= DemoEndMenuUI_OnMainMenuButtonPressed;

        SceneController.OnNoMoreLevels -= SceneController_OnNoMoreLevels;

        PlayVideo.OnVideoFinished -= PlayVideo_OnVideoFinished;
    }

    private void LevelEnd_OnPlayerEnterLevelEnd()
    {
        UpdateGameState(GameState.LevelEnd);
        UpdateGameState(GameState.ChoosePowerup);
    }

    private void MainMenuUI_OnStartGameButtonPressed()
    {
        UpdateGameState(GameState.FirstLevel);
        UpdateGameState(GameState.CutSceneStart);
    }

    //private void SceneController_OnLevelLoaded()
    //{
    //    UpdateGameState(GameState.CutSceneStart);
    //}

    private void SignalBossLevel_OnEnterBossLevel()
    {
        UpdateGameState(GameState.BossFight);
        UpdateGameState(GameState.Gameplay);
    }

    private void PauseMenuUI_OnPauseMainMenuButtonPressed()
    {
        UpdateGameState(GameState.GameRestart);
        UpdateGameState(GameState.PreGameMenu);
    }

    private void BoonChoiceUI_OnCardSelected(int cardIndex)
    {
        UpdateGameState(GameState.NextLevel);
        UpdateGameState(GameState.CutSceneStart);
    }

    private void BoonChoiceUI_OnSkipChoice()
    {
        UpdateGameState(GameState.NextLevel);
        UpdateGameState(GameState.CutSceneStart);

    }

    private void HandleDeath_OnBossDeath()
    {
        UpdateGameState(GameState.LevelEnd);
        //UpdateGameState(GameState.ChoosePowerup);
        UpdateGameState(GameState.GameFinished);
    }

    private void SignalDemoEnd_OnEnterDemoEnd()
    {
        UpdateGameState(GameState.GameFinished);
    }

    private void SignalDemoEnd_OnExitDemoEnd()
    {
        //UpdateGameState(GameState.GameRestart);
        //UpdateGameState(GameState.PreGameMenu);
    }

    private void HandlePlayerDeath_OnPlayerDeath()
    {
        UpdateGameState(GameState.RunEnd);
        UpdateGameState(GameState.XPTally);
    }

    private void RunEndMenuUI_OnMainMenuButtonPressed()
    {
        UpdateGameState(GameState.GameRestart);
        UpdateGameState(GameState.PreGameMenu);
    }

    private void RunEndMenuUI_OnRetryButtonPressed()
    {
        UpdateGameState(GameState.GameRestart);
        UpdateGameState(GameState.FirstLevel);
        UpdateGameState(GameState.CutSceneStart);
        //UpdateGameState(GameState.LevelStart);
        //UpdateGameState(GameState.Gameplay);
    }

    private void UIController_OnPauseMenuActive(bool isActive)
    {
        if (isActive)
        {
            UpdateGameState(GameState.GamePaused);
        }
        else
        {
            UpdateGameState(GameState.Gameplay);
        }
    }

    private void DemoEndMenuUI_OnMainMenuButtonPressed()
    {
        UpdateGameState(GameState.GameRestart);
        UpdateGameState(GameState.PreGameMenu);
    }

    private void SceneController_OnNoMoreLevels()
    {
        UpdateGameState(GameState.GameRestart);
        UpdateGameState(GameState.PreGameMenu);
    }

    private void PlayVideo_OnVideoFinished()
    {
        UpdateGameState(GameState.CutSceneEnd);
        UpdateGameState(GameState.LevelStart);
        UpdateGameState(GameState.Gameplay);
    }

    public void UpdateGameState(GameState newState)
    {
        State = newState;
        switch (State)
        {
            case GameState.PreGameMenu:
                break;
            case GameState.Transition:
                break;
                case GameState.FirstLevel:
                break;
                case GameState.NextLevel:
                break;
            case GameState.CutSceneStart:
                break;
            case GameState.CutSceneEnd:
                break;
            case GameState.LevelStart:
                break;
            case GameState.Gameplay:
                break;
            case GameState.GamePaused:
                break;
            case GameState.LevelEnd:
                break;
            case GameState.ChoosePowerup:
                break;
            case GameState.BossFight:
                break;
            case GameState.RunEnd:
                break;
            case GameState.XPTally:
                break;
            case GameState.GameRestart:
                break;
            case GameState.GameFinished:
                break;
            case GameState.Credits:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(State), State, null);
        }
        OnGameStateChanged?.Invoke(State);
        PrintState(State);
    }

    private void PrintState(GameState newState)
    {
        Debug.Log($"Current state: {newState}");
    }


    private static void ExitGame()
    {
        // exit play mode or exit application
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
