using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class LevelSelectUI : MonoBehaviour
{
    public static event Action<string> OnLevelSelected;
    public static event Action OnBackButtonPressed;

    [Header("References")]
    //public InputActionAsset InputActions;

    [SerializeField] private UIDocument _uIDocument;

    // Level select menu
    private Button _level1Button;
    private Button _level2Button;
    private Button _level3Button;
    private Button _level4Button;
    private Button _level5Button;
    private Button _backButton;

    private void Awake()
    {
        _level1Button = _uIDocument.rootVisualElement.Q<Button>("Level01");
        _level2Button = _uIDocument.rootVisualElement.Q<Button>("Level02");
        _level3Button = _uIDocument.rootVisualElement.Q<Button>("Level03");
        _level4Button = _uIDocument.rootVisualElement.Q<Button>("Level04");
        _level5Button = _uIDocument.rootVisualElement.Q<Button>("Level05");
        _backButton = _uIDocument.rootVisualElement.Q<Button>("BackButton");
    }

    private void OnEnable()
    {
        _level1Button.clicked += Level1Button_Clicked;
        _level2Button.clicked += Level2Button_Clicked;
        _level3Button.clicked += Level3Button_Clicked;
        _level4Button.clicked += Level4Button_Clicked;
        _level5Button.clicked += Level5Button_Clicked;
        _backButton.clicked += BackButton_Clicked;
    }

    private void OnDisable()
    {
        _level1Button.clicked -= Level1Button_Clicked;
        _level2Button.clicked -= Level2Button_Clicked;
        _level3Button.clicked -= Level3Button_Clicked;
        _level4Button.clicked -= Level4Button_Clicked;
        _level5Button.clicked -= Level5Button_Clicked;
        _backButton.clicked -= BackButton_Clicked;
    }

    // level select for debug only
    private void Level1Button_Clicked()
    {
        OnLevelSelected?.Invoke("Level_GenerationTest1-1");
        Debug.Log("Level 1 button clicked");
    }

    private void Level2Button_Clicked()
    {
        OnLevelSelected?.Invoke("Level_GenerationTest1-2");
        Debug.Log("Level 2 button clicked");
    }

    private void Level3Button_Clicked()
    {
        OnLevelSelected?.Invoke("Level_GenerationTest1-3");
        Debug.Log("Level 3 button clicked");
    }

    private void Level4Button_Clicked()
    {
        OnLevelSelected?.Invoke("Level_World1Boss");
        Debug.Log("Level 4 button clicked");
    }

    private void Level5Button_Clicked()
    {
        OnLevelSelected?.Invoke("05Escape");
        Debug.Log("Level 5 button clicked");
    }

    private void BackButton_Clicked()
    {
        OnBackButtonPressed?.Invoke();
        Debug.Log("Back button clicked");
    }

}
