using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class DemoEndMenuUI : MonoBehaviour
{
    public static event Action OnDemoEndFeedbackButtonPressed;
    public static event Action OnDemoEndWishlistButtonPressed;
    public static event Action OnDemoEndRestartButtonPressed;
    public static event Action OnDemoEndMainMenuButtonPressed;
    public static event Action OnDemoEndExitGameButtonPressed;

    [Header("References")]
    [SerializeField] private UIDocument _uIDocument;

    // Demo end menu
    private Button _feedbackButton;
    private Button _wishlistButton;
    private Button _demoEndRestartButton;
    private Button _demoEndMainMenuButton;
    private Button _demoEndExitGameButton;

    private void Awake()
    {
        _feedbackButton = _uIDocument.rootVisualElement.Q<Button>("FeedbackButton");
        _wishlistButton = _uIDocument.rootVisualElement.Q<Button>("WishlistButton");
        _demoEndRestartButton = _uIDocument.rootVisualElement.Q<Button>("DemoEndRestartButton");
        _demoEndMainMenuButton = _uIDocument.rootVisualElement.Q<Button>("DemoEndMainMenuButton");
        _demoEndExitGameButton = _uIDocument.rootVisualElement.Q<Button>("DemoEndExitGameButton");
    }

    private void OnEnable()
    {
        _feedbackButton.clicked += GoToFeedbackURL;
        _wishlistButton.clicked += GoToWishlistURL;
        _demoEndRestartButton.clicked += RestartButton_Clicked;
        _demoEndMainMenuButton.clicked += MainMenuButton_Clicked;
        _demoEndExitGameButton.clicked += ExitGameButton_Clicked;
    }

    private void OnDisable()
    {
        _feedbackButton.clicked -= GoToFeedbackURL;
        _wishlistButton.clicked -= GoToWishlistURL;
        _demoEndRestartButton.clicked -= RestartButton_Clicked;
        _demoEndMainMenuButton.clicked -= MainMenuButton_Clicked;
        _demoEndExitGameButton.clicked -= ExitGameButton_Clicked;
    }

    private void FeedbackButton_Clicked()
    {
        OnDemoEndFeedbackButtonPressed?.Invoke();
        Debug.Log("Demo end feedback button clicked.");
    }

    private void WishlistButton_Clicked()
    {
        OnDemoEndWishlistButtonPressed?.Invoke();
        Debug.Log("Demo end wishlist button clicked.");
    }

    private void RestartButton_Clicked()
    {
        OnDemoEndRestartButtonPressed?.Invoke();
        Debug.Log("Demo end restart button clicked.");
    }

    private void MainMenuButton_Clicked()
    {
        OnDemoEndMainMenuButtonPressed?.Invoke();
        Debug.Log("Demo end main menu button clicked.");
    }

    private void ExitGameButton_Clicked()
    {
        OnDemoEndExitGameButtonPressed?.Invoke();
        Debug.Log("Demo end exit game button clicked.");
    }

    private void GoToFeedbackURL()
    {
        Application.OpenURL("https://docs.google.com/forms/d/e/1FAIpQLSdK5uCWNN2ZB1BtHCpa-almDtcnXEiznWxrKDvu8oomTZYBug/viewform?usp=publish-editor");
        Debug.Log("Demo end feedback button clicked.");
    }

    private void GoToWishlistURL()
    {
        Application.OpenURL("https://store.steampowered.com/app/4988120/CUBEMAN_IS_REAL/");
        Debug.Log("Demo end wishlist button clicked.");
    }

}
