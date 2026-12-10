using UnityEngine;

public class UISoundManager : MonoBehaviour
{
    public SoundCollection UISounds;

    private void OnEnable()
    {
        MainMenuUI.OnButtonSelected += PlaySelectSFX;
    }

    private void OnDisable()
    {
        MainMenuUI.OnButtonSelected -= PlaySelectSFX;
    }

    private void PlaySelectSFX()
    {
        UISounds.PlaySound("ButtonSelected", transform);
    }
}
