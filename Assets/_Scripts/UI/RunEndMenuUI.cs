using System;
using UnityEngine;
using UnityEngine.UIElements;

public class RunEndMenuUI : MonoBehaviour
{
    public static event Action OnRetryButtonPressed;
    public static event Action OnMainMenuButtonPressed;

    [Header("References")]
    [SerializeField] private UIDocument _uIDocument;

    // Run end menu
    private Button _retryButton;
    private Button _mainMenu;

    private void Awake()
    {
        _retryButton = _uIDocument.rootVisualElement.Q<Button>("RetryButton");
        _mainMenu = _uIDocument.rootVisualElement.Q<Button>("MainMenuButton");
    }

    private void OnEnable()
    {
        _retryButton.clicked += RetryButton_clicked;
        _mainMenu.clicked += MainMenuButton_Clicked;
    }

    private void OnDisable()
    {
        _retryButton.clicked -= RetryButton_clicked;
        _mainMenu.clicked -= MainMenuButton_Clicked;
    }

    private void RetryButton_clicked()
    {
        OnRetryButtonPressed?.Invoke();
        Debug.Log("Retry button clicked, event invoked.");
    }

    private void MainMenuButton_Clicked()
    {
        OnMainMenuButtonPressed?.Invoke();
        Debug.Log("Main Menu button clicked, event invoked.");
    }

}
