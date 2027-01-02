using UnityEngine;

public class Shield : MonoBehaviour
{
    public GameObject ShieldVisual;

    private void OnEnable()
    {
        PlayerBodyCollisions.OnDamageCollision += PlayerCollisions_OnDamageCollision;
        ShieldPlayer.OnShield += ShieldPlayer_OnShield;
        HandleGameState.OnGameStateChanged += HandleGameState_OnGameStateChanged;
    }

    private void OnDisable()
    {
        PlayerBodyCollisions.OnDamageCollision -= PlayerCollisions_OnDamageCollision;
        ShieldPlayer.OnShield -= ShieldPlayer_OnShield;
        HandleGameState.OnGameStateChanged -= HandleGameState_OnGameStateChanged;
    }

    private void PlayerCollisions_OnDamageCollision()
    {
        if (!GetIsShieldActive())
        {
            return;
        }
        SetShieldActive(false);
    }

    private void ShieldPlayer_OnShield()
    {
        SetShieldActive(true);
    }

    private void HandleGameState_OnGameStateChanged(HandleGameState.GameState state)
    {
        if (state == HandleGameState.GameState.GameRestart || state == HandleGameState.GameState.PreGameMenu)
        {
            SetShieldActive(false);
        }
    }

    public bool GetIsShieldActive()
    {
        return ShieldVisual.activeSelf;
    }

    private void SetShieldActive(bool shieldActive)
    {
        ShieldVisual.SetActive(shieldActive);
    }
}
