using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PauseMenuUI : MonoBehaviour
{
    public static event Action OnResumeButtonPressed;
    public static event Action OnPauseMainMenuButtonPressed;
    public static event Action OnPauseExitGameButtonPressed;

    [Header("References")]
    [SerializeField] private UIDocument _uIDocument;

    // Pause menu
    private Button _resumeButton;
    private Button _PauseMainMenuButton;
    private Button _pauseExitGameButton;


    private void Awake()
    {
        _resumeButton = _uIDocument.rootVisualElement.Q<Button>("ResumeButton");
        _PauseMainMenuButton = _uIDocument.rootVisualElement.Q<Button>("PauseMainMenuButton");
        _pauseExitGameButton = _uIDocument.rootVisualElement.Q<Button>("PauseExitGameButton");
    }

    private void OnEnable()
    {
        _resumeButton.clicked += ResumeButton_Clicked;
        _PauseMainMenuButton.clicked += PauseMainMenuButton_Clicked;
        _pauseExitGameButton.clicked += PauseExitGameButton_Clicked;
    }

    private void OnDisable()
    {
        _resumeButton.clicked -= ResumeButton_Clicked;
        _PauseMainMenuButton.clicked -= PauseMainMenuButton_Clicked;
        _pauseExitGameButton.clicked -= PauseExitGameButton_Clicked;
    }

    private void ResumeButton_Clicked()
    {
        OnResumeButtonPressed?.Invoke();
    }

    private void PauseMainMenuButton_Clicked()
    {
        OnPauseMainMenuButtonPressed?.Invoke();
    }

    private void PauseExitGameButton_Clicked()
    {
        OnPauseExitGameButtonPressed?.Invoke();
    }

}
