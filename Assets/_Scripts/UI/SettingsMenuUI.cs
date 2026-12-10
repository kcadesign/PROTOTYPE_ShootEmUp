using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using System;

public class SettingsMenuUI : MonoBehaviour
{
    public static event Action OnBackButtonPressed;
public static event Action<float> OnMasterVolumeChanged;
public static event Action<float> OnSFXVolumeChanged;
public static event Action<float> OnBGMVolumeChanged;

    [Header("References")]
    public InputActionAsset InputActions;
    [SerializeField] private UIDocument _uIDocument;

    private InputAction _cancel;

    // Buttons
    private Button _controlsButton;
    private Button _firstControlsButton;
    private Button _gameplayButton;
    private Button _firstGameplayButton;
    private Button _graphicsButton;
    private Button _firstGraphicsButton;

    private Button _soundButton;
    private Slider _mainSoundSlider;
    private Slider _sfxSlider;
    private Slider _bgmSlider;
    private Button _languageButton;
    private Button _firstLanguageButton;
    private Button _accessibilityButton;
    private Toggle _firstAccessibilityToggle;
    private Button _backButton;

    // UI Panels
    private VisualElement _contentContainer;
    private VisualElement _controlsPanel;
    private VisualElement _gameplayPanel;
    private VisualElement _graphicsPanel;
    private VisualElement _soundPanel;
    private VisualElement _languagePanel;
    private VisualElement _accessibilityPanel;

    private void Awake()
    {
        _cancel = InputActions.FindAction("Cancel");

        // Get button references
        _controlsButton = _uIDocument.rootVisualElement.Q<Button>("ControlsSettingButton");
        _firstControlsButton = _uIDocument.rootVisualElement.Q<Button>("SetJumpButton");

        _gameplayButton = _uIDocument.rootVisualElement.Q<Button>("GameplaySettingButton");
        _firstGameplayButton = _uIDocument.rootVisualElement.Q<Button>("ResetButton");

        _graphicsButton = _uIDocument.rootVisualElement.Q<Button>("GraphicsSettingButton");
        _firstGraphicsButton = _uIDocument.rootVisualElement.Q<Button>("60fpsButton");

        _soundButton = _uIDocument.rootVisualElement.Q<Button>("SoundSettingButton");
        _mainSoundSlider = _uIDocument.rootVisualElement.Q<Slider>("MainSoundSlider");
        _sfxSlider = _uIDocument.rootVisualElement.Q<Slider>("SFXSlider");
        _bgmSlider = _uIDocument.rootVisualElement.Q<Slider>("BGMSlider");

        _languageButton = _uIDocument.rootVisualElement.Q<Button>("LanguageSettingButton");
        _firstLanguageButton = _uIDocument.rootVisualElement.Q<Button>("EnglishButton");

        _accessibilityButton = _uIDocument.rootVisualElement.Q<Button>("AccessibilitySettingButton");
        _firstAccessibilityToggle = _uIDocument.rootVisualElement.Q<Toggle>("HighContrastToggle");

        _backButton = _uIDocument.rootVisualElement.Q<Button>("BackSettingButton");

        // Get panel references
        _contentContainer = _uIDocument.rootVisualElement.Q<VisualElement>("ContentContainer");
        _controlsPanel = _uIDocument.rootVisualElement.Q<VisualElement>("ControlsSettingsContent");
        _gameplayPanel = _uIDocument.rootVisualElement.Q<VisualElement>("GameplaySettingsContent");
        _graphicsPanel = _uIDocument.rootVisualElement.Q<VisualElement>("GraphicsSettingsContent");
        _soundPanel = _uIDocument.rootVisualElement.Q<VisualElement>("SoundSettingsContent");
        _languagePanel = _uIDocument.rootVisualElement.Q<VisualElement>("LanguageSettingsContent");
        _accessibilityPanel = _uIDocument.rootVisualElement.Q<VisualElement>("AccessibilitySettingsContent");
    }

    private void OnEnable()
    {
        _controlsButton.clicked += ControlsButton_Clicked;
        _gameplayButton.clicked += GameplayButton_Clicked;
        _graphicsButton.clicked += GraphicsButton_Clicked;
        _soundButton.clicked += SoundButton_Clicked;
        _languageButton.clicked += LanguageButton_Clicked;
        _accessibilityButton.clicked += AccessibilityButton_Clicked;
        _backButton.clicked += BackButton_Clicked;

        _mainSoundSlider.RegisterValueChangedCallback(evt => OnMasterVolumeChanged?.Invoke(evt.newValue));
        _sfxSlider.RegisterValueChangedCallback(evt => OnSFXVolumeChanged?.Invoke(evt.newValue));
        _bgmSlider.RegisterValueChangedCallback(evt => OnBGMVolumeChanged?.Invoke(evt.newValue));
    }

    private void OnDisable()
    {
        _controlsButton.clicked -= ControlsButton_Clicked;
        _gameplayButton.clicked -= GameplayButton_Clicked;
        _graphicsButton.clicked -= GraphicsButton_Clicked;
        _soundButton.clicked -= SoundButton_Clicked;
        _languageButton.clicked -= LanguageButton_Clicked;
        _accessibilityButton.clicked -= AccessibilityButton_Clicked;
        _backButton.clicked -= BackButton_Clicked;

        _mainSoundSlider.UnregisterValueChangedCallback(evt => OnMasterVolumeChanged?.Invoke(evt.newValue));
        _sfxSlider.UnregisterValueChangedCallback(evt => OnSFXVolumeChanged?.Invoke(evt.newValue));
        _bgmSlider.UnregisterValueChangedCallback(evt => OnBGMVolumeChanged?.Invoke(evt.newValue));
    }

    private void Start()
    {
        HideAllContentUIPanels();
    }

    private void Update()
    {
        if (_controlsPanel.style.display == DisplayStyle.Flex && _cancel.WasPressedThisFrame())
        {
            _controlsButton.Focus();
            HideUIPanel(_controlsPanel);
        }
        else if (_gameplayPanel.style.display == DisplayStyle.Flex && _cancel.WasPressedThisFrame())
        {
            _gameplayButton.Focus();
            HideUIPanel(_gameplayPanel);
        }
        else if (_graphicsPanel.style.display == DisplayStyle.Flex && _cancel.WasPressedThisFrame())
        {
            _graphicsButton.Focus();
            HideUIPanel(_graphicsPanel);
        }
        else if (_soundPanel.style.display == DisplayStyle.Flex && _cancel.WasPressedThisFrame())
        {
            _soundButton.Focus();
            HideUIPanel(_soundPanel);
        }
        else if (_languagePanel.style.display == DisplayStyle.Flex && _cancel.WasPressedThisFrame())
        {
            _languageButton.Focus();
            HideUIPanel(_languagePanel);
        }
        else if (_accessibilityPanel.style.display == DisplayStyle.Flex && _cancel.WasPressedThisFrame())
        {
            _accessibilityButton.Focus();
            HideUIPanel(_accessibilityPanel);
        }
    }

    private void ControlsButton_Clicked()
    {
        ShowUIPanel(_controlsPanel);
        _firstControlsButton.Focus();
    }

    private void GameplayButton_Clicked()
    {
        ShowUIPanel(_gameplayPanel);
        _firstGameplayButton.Focus();
    }

    private void GraphicsButton_Clicked()
    {
        ShowUIPanel(_graphicsPanel);
        _firstGraphicsButton.Focus();
    }

    private void SoundButton_Clicked()
    {
        ShowUIPanel(_soundPanel);
        _mainSoundSlider.Focus();
    }

    private void LanguageButton_Clicked()
    {
        ShowUIPanel(_languagePanel);
        _firstLanguageButton.Focus();
    }

    private void AccessibilityButton_Clicked()
    {
        ShowUIPanel(_accessibilityPanel);
        _firstAccessibilityToggle.Focus();
    }

    private void BackButton_Clicked()
    {
        OnBackButtonPressed?.Invoke();
        Debug.Log("Back button clicked");
    }

    // Helper functions
    private void ShowUIPanel(VisualElement panelToShow)
    {
        foreach (VisualElement child in _contentContainer.Children())
        {
            child.style.display = DisplayStyle.None;
        }
        panelToShow.style.display = DisplayStyle.Flex;
        Debug.Log($"{panelToShow.name} panel set to display flex");
    }

    private void HideUIPanel(VisualElement panelToHide)
    {
        panelToHide.style.display = DisplayStyle.None;
    }

    private void HideAllContentUIPanels()
    {
        foreach (VisualElement child in _contentContainer.Children())
        {
            child.style.display = DisplayStyle.None;
        }
    }
}
