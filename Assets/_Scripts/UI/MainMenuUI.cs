using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class MainMenuUI : MonoBehaviour
{
    public static event Action OnStartGameButtonPressed;
    public static event Action OnLevelSelectButtonPressed;
    public static event Action OnSettingsButtonPressed;
    public static event Action OnExitButtonPressed;
    //public static event Action OnButtonSelected;

    [Header("References")]
    //public InputActionAsset InputActions;
    [SerializeField] private UIDocument _uIDocument;

    // Main menu buttons
    private Button _mainMenuFeedbackButton;
    private Button _mainMenuWishlistButton;
    private Button _startGameButton;
    private Button _levelSelectButton;
    private Button _mainMenuSettingsButton;
    private Button _exitGameButton;

    //private Button[] _mainMenuButtons;

    private void Awake()
    {
        _mainMenuFeedbackButton = _uIDocument.rootVisualElement.Q<Button>("MainMenuFeedbackButton");
        _mainMenuWishlistButton = _uIDocument.rootVisualElement.Q<Button>("MainMenuWishlistButton");
        _startGameButton = _uIDocument.rootVisualElement.Q<Button>("StartButton");
        _levelSelectButton = _uIDocument.rootVisualElement.Q<Button>("LevelSelectButton");
        _mainMenuSettingsButton = _uIDocument.rootVisualElement.Q<Button>("MainMenuSettingsButton");
        _exitGameButton = _uIDocument.rootVisualElement.Q<Button>("ExitButton");

        //_mainMenuButtons = new Button[]
        //{
        //    _mainMenuFeedbackButton,
        //    _mainMenuWishlistButton,
        //    _startGameButton,
        //    _levelSelectButton,
        //    _mainMenuSettingsButton,
        //    _exitGameButton
        //};

        //foreach (Button button in _mainMenuButtons)
        //{
        //    //button.RegisterCallback<FocusInEvent>(evt => OnButtonSelected?.Invoke());
        //    //Debug.Log($"Registered focus event for button: {button.name}");
        //}
    }

    private void OnEnable()
    {
        _mainMenuFeedbackButton.clicked += GoToFeedbackURL;
        _mainMenuWishlistButton.clicked += GoToWishlistURL;
        _startGameButton.clicked += StartGameButton_Clicked;
        _levelSelectButton.clicked += LevelSelectButton_Clicked;
        _mainMenuSettingsButton.clicked += SettingsButton_Clicked;
        _exitGameButton.clicked += ExitGameButton_Clicked;
    }

    private void OnDisable()
    {
        _mainMenuFeedbackButton.clicked -= GoToFeedbackURL;
        _mainMenuWishlistButton.clicked -= GoToWishlistURL;
        _startGameButton.clicked -= StartGameButton_Clicked;
        _levelSelectButton.clicked -= LevelSelectButton_Clicked;
        _mainMenuSettingsButton.clicked -= SettingsButton_Clicked;
        _exitGameButton.clicked -= ExitGameButton_Clicked;
    }

    private void Start()
    {
        //SetButtonFocus("StartButton");
    }

    private void SetButtonFocus(string buttonName)
    {
        _uIDocument.rootVisualElement.Q<VisualElement>(buttonName).Focus();
    }

    private void StartGameButton_Clicked()
    {
        OnStartGameButtonPressed?.Invoke();
        Debug.Log("Start Game button clicked");
    }

    private void LevelSelectButton_Clicked()
    {
        OnLevelSelectButtonPressed?.Invoke();
        Debug.Log("Level Select button clicked");
    }

    private void SettingsButton_Clicked()
    {
        OnSettingsButtonPressed?.Invoke();
        Debug.Log("Settings button clicked");
    }

    private void ExitGameButton_Clicked()
    {
        OnExitButtonPressed?.Invoke();
        Debug.Log("Exit Game button clicked");
        // exit game in build, stop play mode in editor
        ExitGame();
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
