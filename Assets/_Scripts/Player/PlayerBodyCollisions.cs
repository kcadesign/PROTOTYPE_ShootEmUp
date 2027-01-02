using System;
using System.Collections;
using UnityEngine;

public class PlayerBodyCollisions : MonoBehaviour
{
    public static event Action OnDamageCollision;
    private PlayerMovement _playerMovement;
    private Jump _playerJump;
    private Dash _playerDash;
    private PlayerHealth _playerHealth;
    public Grapple PlayerGrapple;
    private Invincibility _playerInvincibility;
    private Rigidbody2D _playerRigidbody;
    private Collider2D _playerBodyCollider;
    public Shield Shield;

    [Header("Knockback Settings")]
    public float KnockbackDuration = 0.5f;
    public float KnockbackPower = 5f;
    private bool _isKnockbackActive = false;
    public float InvulnerableDuration = 2.0f;
    private bool _isInvulnerable = false;

    [Header("Launch Settings")]
    public float LaunchMultiplier = 1.0f;
    public float PowerupLaunchMultiplier = 1.5f;

    private void Awake()
    {
        _playerMovement = GetComponent<PlayerMovement>();
        _playerJump = GetComponent<Jump>();
        _playerDash = GetComponent<Dash>();
        _playerHealth = GetComponent<PlayerHealth>();
        _playerRigidbody = GetComponent<Rigidbody2D>();
        _playerBodyCollider = GetComponent<Collider2D>();
        _playerInvincibility = GetComponent<Invincibility>();
    }

    private void OnEnable()
    {
        EnemyLaunchMultiplier.OnMultiplyEnemyLaunch += EnemyLaunchMultiplier_OnMultiplyEnemyLaunch;
        HandleGameState.OnGameStateChanged += HandleGameState_OnGameStateChanged;
    }

    private void OnDisable()
    {
        EnemyLaunchMultiplier.OnMultiplyEnemyLaunch -= EnemyLaunchMultiplier_OnMultiplyEnemyLaunch;
        HandleGameState.OnGameStateChanged -= HandleGameState_OnGameStateChanged;
    }

    private void EnemyLaunchMultiplier_OnMultiplyEnemyLaunch()
    {
        MultiplyLaunchMultiplier(PowerupLaunchMultiplier);
        Debug.Log("Launch multiplier increased to: " + LaunchMultiplier);
    }

    private void HandleGameState_OnGameStateChanged(HandleGameState.GameState state)
    {
        if (state == HandleGameState.GameState.GameRestart || state == HandleGameState.GameState.PreGameMenu)
        {
            ResetLaunchMultiplier(PowerupLaunchMultiplier);
            Debug.Log("Launch multiplier reset to: " + LaunchMultiplier);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.IsTouching(_playerBodyCollider)) return;

        // if the player collides with an enemy and is invincible
        if (collision.gameObject.CompareTag("Enemy") && _playerInvincibility.GetPlayerInvincible())
        {

            if (collision.GetComponent<Health>() != null)
            {
                Debug.Log("Player DEALT damage - Collided with: " + collision.gameObject.name);

                collision.GetComponent<Health>().Damage(1);
                _playerJump.DoJump(LaunchMultiplier);
            }
        }
        else if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Obstacle") || collision.gameObject.CompareTag("Boss"))
        {
            if (_playerHealth != null)
            {
                bool protectedFromDamage = Shield.GetIsShieldActive() || GetIsKnockbackActive() || GetIsInvulnerable();
                if (!protectedFromDamage)
                {
                    Debug.Log("Player RECEIVED damage - Collided with TRIGGER: " + collision.gameObject.name);
                    _playerHealth.Damage(1);
                }
                OnDamageCollision?.Invoke();
                // push the player away in the opposite direction of the collision
                Vector2 contactPoint = collision.ClosestPoint(transform.position);
                Vector2 pushDirection = (Vector2)(transform.position) - contactPoint;
                pushDirection.Normalize();

                if (!gameObject.activeSelf) return;
                StartCoroutine(Knockback(KnockbackDuration, KnockbackPower, pushDirection));
            }
        }

        if (collision.CompareTag("Chaser") || collision.CompareTag("Spike"))
        {
            _playerHealth.SetHealthZero();
        }

        if (collision.CompareTag("Explosion"))
        {
            //Debug.Log("Launching from explosion");
            _playerJump.DoAirJump(LaunchMultiplier);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && _playerInvincibility.GetPlayerInvincible())
        {
            if (collision.gameObject.GetComponent<Health>() != null)
            {
                collision.gameObject.GetComponent<Health>().Damage(1);
                _playerJump.DoJump(LaunchMultiplier);
            }
        }
        else if (collision.gameObject.CompareTag("Enemy"))
        {
            if (_playerHealth != null)
            {
                bool protectedFromDamage = Shield.GetIsShieldActive() || GetIsKnockbackActive() || GetIsInvulnerable();
                if (!protectedFromDamage)
                {
                    Debug.Log("Player RECEIVED damage - Collided with COLLIDER: " + collision.gameObject.name);
                    _playerHealth.Damage(1);
                }
                OnDamageCollision?.Invoke();
                // push the player away in the opposite direction of the collision
                Vector2 contactPoint = collision.GetContact(0).point;
                Vector2 pushDirection = (Vector2)(transform.position) - contactPoint;
                pushDirection.Normalize();

                if (!gameObject.activeSelf) return;
                StartCoroutine(Knockback(KnockbackDuration, KnockbackPower, pushDirection));
            }
        }

        if (collision.gameObject.CompareTag("Chaser") || collision.gameObject.CompareTag("Spike"))
        {
            _playerHealth.SetHealthZero();
        }
    }

    private IEnumerator Knockback(float duration, float power, Vector2 direction)
    {
        _isKnockbackActive = true;
        StartCoroutine(Invulnerable(InvulnerableDuration));
        _playerMovement.DisableMovementInput();

        _playerRigidbody.linearVelocity = Vector2.zero;
        _playerRigidbody.AddForce(direction * power, ForceMode2D.Impulse);

        float timer = 0f;
        // Use FixedUpdate timing so we wait alongside the physics simulation
        while (timer < duration)
        {
            timer += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        _playerMovement.EnableMovementInput();
        _isKnockbackActive = false;
    }

    private IEnumerator Invulnerable(float duration)
    {
        _isInvulnerable = true;
        Debug.Log("Player is now invulnerable");
        yield return new WaitForSeconds(duration);
        _isInvulnerable = false;
        Debug.Log("Player is no longer invulnerable");
    }

    public bool GetIsKnockbackActive()
    {
        return _isKnockbackActive;
    }

    public bool GetIsInvulnerable()
    {
        return _isInvulnerable;
    }

    public void MultiplyLaunchMultiplier(float amount)
    {
        LaunchMultiplier *= amount;
    }

    public void ResetLaunchMultiplier(float amount)
    {
        LaunchMultiplier /= amount;
    }
}
