using System;
using UnityEngine;
using UnityEngine.UIElements;

public class BoonChoiceUI : MonoBehaviour
{
    public static event Action<int> OnCardSelected; // Pass the index of the selected card (0, 1, or 2)
    public static event Action OnSkipChoice; // Event for skipping the choice

    [Header("References")]
    //public InputActionAsset InputActions;
    public PlayerStats PlayerStatsData;
    public CardUI CardUIData;
    [SerializeField] private UIDocument _uIDocument;

    // Boon choice menu
    private Button _choice1Button;
    private Button _choice2Button;
    private Button _choice3Button;
    private Button _skipChoiceButton;

    private void Awake()
    {
        _choice1Button = _uIDocument.rootVisualElement.Q<Button>("Choice1Button");
        _choice2Button = _uIDocument.rootVisualElement.Q<Button>("Choice2Button");
        _choice3Button = _uIDocument.rootVisualElement.Q<Button>("Choice3Button");
        _skipChoiceButton = _uIDocument.rootVisualElement.Q<Button>("SkipButton");
    }

    private void OnEnable()
    {
        _choice1Button.clicked += Choice1Button_Clicked;
        _choice2Button.clicked += Choice2Button_Clicked;
        _choice3Button.clicked += Choice3Button_Clicked;
        _skipChoiceButton.clicked += SkipChoiceButton_Clicked;
    }

    private void OnDisable()
    {
        _choice1Button.clicked -= Choice1Button_Clicked;
        _choice2Button.clicked -= Choice2Button_Clicked;
        _choice3Button.clicked -= Choice3Button_Clicked;
        _skipChoiceButton.clicked -= SkipChoiceButton_Clicked;
    }

    private void Choice1Button_Clicked()
    {
        int card1Cost = CardUIData.GetCardCost(0);
        if (card1Cost > PlayerStatsData.GetCurrentCurrency())
        {
            Debug.Log("Not enough currency to purchase Card 1");
            return;
        }
        Debug.Log("Choice 1 button clicked");
        OnCardSelected?.Invoke(0); // Invoke the event with the index of the selected card
        PlayerStatsData.SubtractFromCurrentCurrency(card1Cost); // subtract used currency from player stats
    }

    private void Choice2Button_Clicked()
    {
        int card2Cost = CardUIData.GetCardCost(1);
        if (card2Cost > PlayerStatsData.GetCurrentCurrency())
        {
            Debug.Log("Not enough currency to purchase Card 2");
            return;
        }
        Debug.Log("Choice 2 button clicked");
        OnCardSelected?.Invoke(1); // Invoke the event with the index of the selected card
        PlayerStatsData.SubtractFromCurrentCurrency(card2Cost); // subtract used currency from player stats
    }

    private void Choice3Button_Clicked()
    {
        int card3Cost = CardUIData.GetCardCost(2);
        if (card3Cost > PlayerStatsData.GetCurrentCurrency())
        {
            Debug.Log("Not enough currency to purchase Card 3");
            return;
        }
        Debug.Log("Choice 3 button clicked");
        OnCardSelected?.Invoke(2); // Invoke the event with the index of the selected card
        PlayerStatsData.SubtractFromCurrentCurrency(card3Cost); // subtract used currency from player stats
    }

    private void SkipChoiceButton_Clicked()
    {
        OnSkipChoice?.Invoke();
        Debug.Log("Skip Choice button clicked");
    }


}
