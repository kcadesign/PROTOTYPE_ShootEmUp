using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class UIController : MonoBehaviour
{
    public static event Action OnToggleAirJumpPressed;
    public static event Action OnAddAirJumpPressed;
    public static event Action OnResetButtonPressed;
    public static event Action OnZone2ButtonPressed;

    public static event Action OnNextLevelRequested;
    public static event Action OnSceneReloadRequested;

    public static event Action<bool> OnPauseMenuActive;

    [Header("References")]
    public InputActionAsset InputActions;
    public PlayerStats PlayerStatsData;
    public CardUI CardUIData;
    [SerializeField] private UIDocument _uIDocument;

    // Panels
    private VisualElement _mainMenuPanel;
    private VisualElement _levelSelectPanel;
    private VisualElement _transitionPanel;
    private VisualElement _HUDPanel;
    private VisualElement _boonChoicePanel;
    private VisualElement _XPPanel;
    private VisualElement _pausePanel;
    private VisualElement _demoEndPanel;

    // HUD
    private Button _toggleAirJumpButton;
    private Button _addAirJumpButton;
    private Button _zone2Button;
    private Button _resetButton;

    // Pause menu
    private Button _resumeButton;
    private Button _PauseMainMenuButton;
    private Button _pauseExitGameButton;
    private InputAction _pause;
    private bool _isPauseMenuActive = false;
    private bool _canPause = false;

    // Demo end menu
    private Button _feedbackButton;
    private Button _wishlistButton;
    private Button _demoEndRestartButton;
    private Button _demoEndMainMenuButton;
    private Button _demoEndExitGameButton;

    [Header("Scene Transition")]
    public float TransitionLength = 1f;
    public float TransitionHoldLength = 2f;
    public Translate _transitionStartPosition = new Translate(0, Screen.height, 0);
    public Translate _transitionMidPosition = new Translate(0, 0, 0);
    public Translate _transitionEndPosition = new Translate(0, -Screen.height, 0);

    private void Awake()
    {
        _pause = InputActions.FindAction("Pause");

        _mainMenuPanel = _uIDocument.rootVisualElement.Q<VisualElement>("MainMenu");
        _levelSelectPanel = _uIDocument.rootVisualElement.Q<VisualElement>("LevelSelectMenu");
        _transitionPanel = _uIDocument.rootVisualElement.Q<VisualElement>("Transition");
        _HUDPanel = _uIDocument.rootVisualElement.Q<VisualElement>("HUD");
        _XPPanel = _uIDocument.rootVisualElement.Q<VisualElement>("Experience");
        _boonChoicePanel = _uIDocument.rootVisualElement.Q<VisualElement>("BoonChoice");
        _pausePanel = _uIDocument.rootVisualElement.Q<VisualElement>("PauseMenu");
        _demoEndPanel = _uIDocument.rootVisualElement.Q<VisualElement>("DemoEndMenu");

        _toggleAirJumpButton = _uIDocument.rootVisualElement.Q<Button>("ToggleAirJump");
        _addAirJumpButton = _uIDocument.rootVisualElement.Q<Button>("AddAirJump");
        _resetButton = _uIDocument.rootVisualElement.Q<Button>("ResetButton");
        _zone2Button = _uIDocument.rootVisualElement.Q<Button>("Zone2Button");

        _resumeButton = _uIDocument.rootVisualElement.Q<Button>("ResumeButton");
        _PauseMainMenuButton = _uIDocument.rootVisualElement.Q<Button>("PauseMainMenuButton");
        _pauseExitGameButton = _uIDocument.rootVisualElement.Q<Button>("PauseExitGameButton");

        _feedbackButton = _uIDocument.rootVisualElement.Q<Button>("FeedbackButton");
        _wishlistButton = _uIDocument.rootVisualElement.Q<Button>("WishlistButton");
        _demoEndRestartButton = _uIDocument.rootVisualElement.Q<Button>("DemoEndRestartButton");
        _demoEndMainMenuButton = _uIDocument.rootVisualElement.Q<Button>("DemoEndMainMenuButton");
        _demoEndExitGameButton = _uIDocument.rootVisualElement.Q<Button>("DemoEndExitGameButton");

    }

    private void OnEnable()
    {
        InputActions.FindActionMap("UI").Enable();

        HandleGameState.OnGameStateChanged += HandleGameState_OnGameStateChanged;

        MainMenuUI.OnStartGameButtonPressed += MainMenuUI_OnStartButtonPressed;
        MainMenuUI.OnLevelSelectButtonPressed += MainMenuUI_OnLevelSelectButtonPressed;

        LevelSelectUI.OnLevelSelected += LevelSelectUI_OnLevelSelected;

        BoonChoiceUI.OnCardSelected += BoonChoiceUI_OnCardSelected;
        BoonChoiceUI.OnSkipChoice += BoonChoiceUI_OnSkipChoice;

        RunEndMenuUI.OnRetryButtonPressed += RunEndMenuUI_OnRetryButtonPressed;
        RunEndMenuUI.OnMainMenuButtonPressed += RunEndMenuUI_OnMainMenuButtonPressed;

        _toggleAirJumpButton.clicked += ToggleAirJumpButton_Clicked;
        _addAirJumpButton.clicked += AddAirJumpButton_Clicked;
        _resetButton.clicked += ResetButton_clicked;
        _zone2Button.clicked += Zone2Button_clicked;

        _resumeButton.clicked += ResumeButton_Clicked;
        _PauseMainMenuButton.clicked += RunEndMenuUI_OnMainMenuButtonPressed;
        _pauseExitGameButton.clicked += ExitGameButton_Clicked;

        _feedbackButton.clicked += GoToFeedbackURL;
        _wishlistButton.clicked += GoToWishlistURL;
        _demoEndRestartButton.clicked += RunEndMenuUI_OnRetryButtonPressed;
        _demoEndMainMenuButton.clicked += RunEndMenuUI_OnMainMenuButtonPressed;
        _demoEndExitGameButton.clicked += ExitGameButton_Clicked;

        LevelEnd.OnPlayerEnterLevelEnd += LevelEnd_OnPlayerEnterLevelEnd;
        HandleDeath.OnBossDeath += HandleDeath_OnBossDeath;
        SceneController.OnNoMoreLevels += SceneController_OnNoMoreLevels;
        PlayerExperienceManager.OnExpTallied += PlayerExperienceManager_OnExpTallied;
    }

    private void OnDisable()
    {
        InputActions.FindActionMap("UI").Disable();

        HandleGameState.OnGameStateChanged -= HandleGameState_OnGameStateChanged;

        MainMenuUI.OnStartGameButtonPressed -= MainMenuUI_OnStartButtonPressed;
        MainMenuUI.OnLevelSelectButtonPressed -= MainMenuUI_OnLevelSelectButtonPressed;

        LevelSelectUI.OnLevelSelected -= LevelSelectUI_OnLevelSelected;

        BoonChoiceUI.OnCardSelected -= BoonChoiceUI_OnCardSelected;
        BoonChoiceUI.OnSkipChoice -= BoonChoiceUI_OnSkipChoice;

        RunEndMenuUI.OnRetryButtonPressed -= RunEndMenuUI_OnRetryButtonPressed;
        RunEndMenuUI.OnMainMenuButtonPressed -= RunEndMenuUI_OnMainMenuButtonPressed;

        _toggleAirJumpButton.clicked -= ToggleAirJumpButton_Clicked;
        _addAirJumpButton.clicked -= AddAirJumpButton_Clicked;
        _resetButton.clicked -= ResetButton_clicked;
        _zone2Button.clicked -= Zone2Button_clicked;

        _resumeButton.clicked -= ResumeButton_Clicked;
        _PauseMainMenuButton.clicked -= RunEndMenuUI_OnMainMenuButtonPressed;
        _pauseExitGameButton.clicked -= ExitGameButton_Clicked;

        _feedbackButton.clicked -= GoToFeedbackURL;
        _wishlistButton.clicked -= GoToWishlistURL;
        _demoEndRestartButton.clicked -= RunEndMenuUI_OnRetryButtonPressed;
        _demoEndMainMenuButton.clicked -= RunEndMenuUI_OnMainMenuButtonPressed;
        _demoEndExitGameButton.clicked -= ExitGameButton_Clicked;

        _resumeButton.clicked -= ResumeButton_Clicked;

        LevelEnd.OnPlayerEnterLevelEnd -= LevelEnd_OnPlayerEnterLevelEnd;
        HandleDeath.OnBossDeath -= HandleDeath_OnBossDeath;
        SceneController.OnNoMoreLevels -= SceneController_OnNoMoreLevels;
        PlayerExperienceManager.OnExpTallied -= PlayerExperienceManager_OnExpTallied;
    }

    private void Start()
    {
        StartCoroutine(Transition(_mainMenuPanel, TransitionLength, TransitionHoldLength));
    }

    private void SetButtonFocus(string buttonName)
    {
        _uIDocument.rootVisualElement.Q<VisualElement>(buttonName).Focus();
    }

    private void Update()
    {
        // FIX: Replace with consistent pause input across controlers (KB = Escape, Gamepad = Options)
        if (_pause != null && _pause.WasPressedThisFrame() && !_isPauseMenuActive && _canPause)
        {
            OnPauseMenuActive?.Invoke(true);
            ShowUIPanel(_pausePanel);
            _isPauseMenuActive = true;
        }
        else if (_pause != null && _pause.WasPressedThisFrame() && _isPauseMenuActive && _canPause)
        {
            OnPauseMenuActive?.Invoke(false);
            ShowUIPanel(_HUDPanel);
            _isPauseMenuActive = false;
        }
    }

    private void HandleGameState_OnGameStateChanged(HandleGameState.GameState newState)
    {
        switch (newState)
        {
            case HandleGameState.GameState.PreGameMenu:
                _canPause = false;
                break;
            case HandleGameState.GameState.Transition:
                _canPause = false;
                break;
            case HandleGameState.GameState.LevelStart:
                _canPause = false;
                break;
            case HandleGameState.GameState.Gameplay:
                _canPause = true;
                break;
            case HandleGameState.GameState.GamePaused:
                _canPause = true;
                SetButtonFocus("ResumeButton");
                break;
            case HandleGameState.GameState.Shop:
                _canPause = false;
                break;
            case HandleGameState.GameState.LevelEnd:
                _canPause = false;
                break;
            case HandleGameState.GameState.ChoosePowerup:
                _canPause = false;
                SetButtonFocus("Choice1Button");
                break;
            case HandleGameState.GameState.BossFight:
                _canPause = true;
                break;
            case HandleGameState.GameState.RunEnd:
                _canPause = false;
                StartCoroutine(Transition(_XPPanel, TransitionLength, TransitionHoldLength));
                break;
            case HandleGameState.GameState.XPTally:
                _canPause = false;
                InputActions.FindActionMap("UI").Disable();
                break;
            case HandleGameState.GameState.GameRestart:
                //StartCoroutine(Transition(_mainMenuPanel, TransitionLength, TransitionHoldLength));
                _canPause = false;
                break;
            case HandleGameState.GameState.GameFinished:
                _canPause = false;
                StartCoroutine(Transition(_demoEndPanel, TransitionLength, TransitionHoldLength));
                break;
            case HandleGameState.GameState.Credits:
                _canPause = false;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(newState), newState, null);
        }
    }

    private void MainMenuUI_OnStartButtonPressed()
    {
        StartCoroutine(Transition(_HUDPanel, TransitionLength, TransitionHoldLength));
    }

    private void MainMenuUI_OnLevelSelectButtonPressed()
    {
        StartCoroutine(Transition(_levelSelectPanel, TransitionLength, TransitionHoldLength));
    }

    private void LevelSelectUI_OnLevelSelected(string levelName)
    {
        Debug.Log($"Level selected: {levelName}");
        StartCoroutine(Transition(_HUDPanel, TransitionLength, TransitionHoldLength));
    }

    private void BackButton_Clicked()
    {
        StartCoroutine(Transition(_mainMenuPanel, TransitionLength, TransitionHoldLength));
        Debug.Log("Back button clicked");
    }


    private void ToggleAirJumpButton_Clicked()
    {
        OnToggleAirJumpPressed?.Invoke();
        Debug.Log("Toggle Air Jump button clicked, event invoked.");
    }

    private void AddAirJumpButton_Clicked()
    {
        OnAddAirJumpPressed?.Invoke();
        Debug.Log("Add Air Jump button clicked, event invoked.");
    }

    private void ResetButton_clicked()
    {
        OnResetButtonPressed?.Invoke();
        StartCoroutine(SceneReload(TransitionLength, TransitionHoldLength));
        Debug.Log("Reset button clicked, event invoked.");
    }

    private void Zone2Button_clicked()
    {
        OnZone2ButtonPressed?.Invoke();
        Debug.Log("Zone 2 button clicked, event invoked.");
    }

    private void BoonChoiceUI_OnCardSelected(int cardIndex)
    {
        Debug.Log($"Card selected: {cardIndex}");
        StartCoroutine(Transition(OnNextLevelRequested, _HUDPanel, TransitionLength, TransitionHoldLength));
    }

    private void BoonChoiceUI_OnSkipChoice()
    {
        Debug.Log("Skip choice button clicked");
        StartCoroutine(Transition(OnNextLevelRequested, _HUDPanel, TransitionLength, TransitionHoldLength));
    }

    private void RunEndMenuUI_OnRetryButtonPressed()
    {
        StartCoroutine(Transition(_HUDPanel, TransitionLength, TransitionHoldLength));
        Debug.Log("Transitioning to HUD panel.");
    }

    private void RunEndMenuUI_OnMainMenuButtonPressed()
    {
        StartCoroutine(Transition(_mainMenuPanel, TransitionLength, TransitionHoldLength));
        Debug.Log("Transitioning to main menu panel.");
    }

    private void ResumeButton_Clicked()
    {
        // hide pause menu, show HUD, invoke event to unpause game
        ShowUIPanel(_HUDPanel);
        OnPauseMenuActive?.Invoke(false);
        _isPauseMenuActive = false;
    }

    private void ExitGameButton_Clicked()
    {
        //OnExitButtonPressed?.Invoke();
        Debug.Log("Exit Game button clicked, event invoked.");
        // exit game in build, stop play mode in editor
        ExitGame();
    }


    private void LevelEnd_OnPlayerEnterLevelEnd()
    {
        StartCoroutine(Transition(_boonChoicePanel, TransitionLength, TransitionHoldLength));
    }

    private void HandleDeath_OnBossDeath()
    {
        // Do not move to next level if demo
        //StartCoroutine(Transition(_boonChoicePanel, TransitionLength, TransitionHoldLength));
    }

    private void SceneController_OnNoMoreLevels()
    {
        StartCoroutine(Transition(_mainMenuPanel, TransitionLength, TransitionHoldLength));
    }

    private void PlayerExperienceManager_OnExpTallied()
    {
        InputActions.FindActionMap("UI").Enable();
    }

    private IEnumerator Transition(VisualElement toElement, float transitionLength, float holdLength)
    {
        // set the transition panel size to be the same as the screen size
        _transitionPanel.style.width = Screen.width;
        _transitionPanel.style.height = Screen.height;

        _transitionPanel.style.translate = _transitionStartPosition;

        _transitionPanel.style.transitionDuration = new StyleList<TimeValue>
        {
            value = new List<TimeValue> { TimeValue.Seconds(transitionLength) }
        };

        _transitionPanel.style.translate = _transitionMidPosition;
        yield return new WaitForSecondsRealtime(transitionLength);

        // set all children of the root visual element to display none
        foreach (VisualElement child in _uIDocument.rootVisualElement.Children())
        {
            child.style.display = DisplayStyle.None;
        }
        // set the transition panel and the toElement to display flex
        _transitionPanel.style.display = DisplayStyle.Flex;
        toElement.style.display = DisplayStyle.Flex;

        yield return new WaitForSecondsRealtime(holdLength);
        _transitionPanel.style.translate = _transitionEndPosition;
        yield return new WaitForSecondsRealtime(transitionLength);

        _transitionPanel.style.transitionDuration = new StyleList<TimeValue>
        {
            value = new List<TimeValue> { TimeValue.Seconds(0) }
        };
        _transitionPanel.style.translate = _transitionStartPosition;
    }

    private IEnumerator Transition(Action action, VisualElement toElement, float transitionLength, float holdLength)
    {
        // set the transition panel size to be the same as the screen size
        _transitionPanel.style.width = Screen.width;
        _transitionPanel.style.height = Screen.height;

        _transitionPanel.style.translate = _transitionStartPosition;

        _transitionPanel.style.transitionDuration = new StyleList<TimeValue>
        {
            value = new List<TimeValue> { TimeValue.Seconds(transitionLength) }
        };

        _transitionPanel.style.translate = _transitionMidPosition;
        yield return new WaitForSecondsRealtime(transitionLength);

        // set all children of the root visual element to display none
        foreach (VisualElement child in _uIDocument.rootVisualElement.Children())
        {
            child.style.display = DisplayStyle.None;
        }
        // set the transition panel and the toElement to display flex
        _transitionPanel.style.display = DisplayStyle.Flex;
        toElement.style.display = DisplayStyle.Flex;

        action?.Invoke();

        yield return new WaitForSecondsRealtime(holdLength);
        _transitionPanel.style.translate = _transitionEndPosition;
        yield return new WaitForSecondsRealtime(transitionLength);

        _transitionPanel.style.transitionDuration = new StyleList<TimeValue>
        {
            value = new List<TimeValue> { TimeValue.Seconds(0) }
        };
        _transitionPanel.style.translate = _transitionStartPosition;
    }

    private IEnumerator SceneReload(float transitionLength, float holdLength) // for debug only
    {
        // set the transition panel size to be the same as the screen size
        _transitionPanel.style.width = Screen.width;
        _transitionPanel.style.height = Screen.height;

        _transitionPanel.style.translate = _transitionStartPosition;

        _transitionPanel.style.transitionDuration = new StyleList<TimeValue>
        {
            value = new List<TimeValue> { TimeValue.Seconds(transitionLength) }
        };

        _transitionPanel.style.translate = _transitionMidPosition;
        yield return new WaitForSecondsRealtime(transitionLength);
        OnSceneReloadRequested?.Invoke();
        yield return new WaitForSecondsRealtime(holdLength);
        _transitionPanel.style.translate = _transitionEndPosition;
        yield return new WaitForSecondsRealtime(transitionLength);

        _transitionPanel.style.transitionDuration = new StyleList<TimeValue>
        {
            value = new List<TimeValue> { TimeValue.Seconds(0) }
        };
        _transitionPanel.style.translate = _transitionStartPosition;

    }

    private void ShowUIPanel(VisualElement panelToShow)
    {
        // set all children of the root visual element to display none
        foreach (VisualElement child in _uIDocument.rootVisualElement.Children())
        {
            child.style.display = DisplayStyle.None;
        }
        // set the panelToShow to display flex
        panelToShow.style.display = DisplayStyle.Flex;
    }

    private static void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
                        Application.Quit();
#endif
    }

    private void GoToFeedbackURL()
    {
        Application.OpenURL("https://docs.google.com/forms/d/e/1FAIpQLSdK5uCWNN2ZB1BtHCpa-almDtcnXEiznWxrKDvu8oomTZYBug/viewform?usp=publish-editor");
    }

    private void GoToWishlistURL()
    {
        Application.OpenURL("https://store.steampowered.com/app/4988120/CUBEMAN_IS_REAL/");
    }
}
