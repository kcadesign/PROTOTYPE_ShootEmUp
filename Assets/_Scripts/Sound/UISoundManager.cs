using UnityEngine;

public class UISoundManager : MonoBehaviour
{
    public SoundCollection UISounds;

    private void OnEnable()
    {
        UIController.OnButtonSelected += PlaySelectSFX;
        UIController.OnButtonClicked += PlayClickSFX;
    }

    private void OnDisable()
    {
        UIController.OnButtonSelected -= PlaySelectSFX;
        UIController.OnButtonClicked -= PlayClickSFX;
    }

    private void PlaySelectSFX()
    {
        UISounds.PlaySound("ButtonSelected", transform);
    }

    private void PlayClickSFX()
    {
        UISounds.PlaySound("ButtonClicked", transform);
    }
}
