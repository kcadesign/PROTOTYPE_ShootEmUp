using System.Collections;
using UnityEngine;

public class SpawnPlayer : MonoBehaviour
{
    public GameObject PlayerPrefab;
    private GameObject _player;
    private GameObject _spawnPointObject;
    private Vector3 _spawnPosition;
    private Vector3 _defaultSpawnPosition = new Vector3(0f, -4.35f, 0f);
    private Collider2D _playerCollider;

    //private void Awake()
    //{
    //    _spawnPoint = GameObject.FindGameObjectWithTag("SpawnPoint");
    //    if (_spawnPoint != null)
    //    {
    //        _spawnPosition = _spawnPoint.transform.position;
    //    }
    //    else
    //    {
    //        Debug.LogWarning("Spawn point not found. Using default spawn position.");
    //        _spawnPosition = _defaultSpawnPosition;
    //    }
    //}

    private void OnEnable()
    {
        HandleGameState.OnGameStateChanged += HandleGameState_OnGameStateChanged;
    }

    private void OnDisable()
    {
        HandleGameState.OnGameStateChanged -= HandleGameState_OnGameStateChanged;
    }

    private void HandleGameState_OnGameStateChanged(HandleGameState.GameState state)
    {
        if (state == HandleGameState.GameState.LevelStart || state == HandleGameState.GameState.BossFight)
        {
            if (_player == null)
            {
                Debug.Log("Player not found. Spawning player at spawn position.");
                InstantiatePlayer();
            }
            else if (_player != null)
            {
                FindAndSetSpawnPoint();
                Debug.Log("Player already exists. Moving player to spawn position: " + _spawnPosition);
                _player.transform.position = _spawnPosition;
                _playerCollider.enabled = true; // Enable the player's collider when the level starts
                Invoke(nameof(ReleaseMovementConstraints), 0.25f);

                if (!_player.activeSelf)
                {
                    Debug.Log("Player inactive. Setting active now and resetting health.");
                    _player.SetActive(true);
                    _player.GetComponent<PlayerHealth>()?.ResetHealth(); // Reset health when respawning
                }
            }
        }
        else if (state == HandleGameState.GameState.LevelEnd)
        {
            if (_player != null)
            {
                _playerCollider.enabled = false; // Disable the player's collider when the level ends
                Invoke(nameof(ConstrainMovement), 0.25f);
            }
        }
        else if (state == HandleGameState.GameState.GameFinished)
        {
            if (_player != null)
            {
                _player.SetActive(false);
            }
        }
    }

    private void InstantiatePlayer()
    {
        FindAndSetSpawnPoint();
        _player = Instantiate(PlayerPrefab, _spawnPosition, Quaternion.identity);
        _playerCollider = _player.GetComponent<Collider2D>();
        Debug.Log("Player instantiated at spawn position: " + _spawnPosition);
        // set the player to not destroy on load so it persists across scenes
        DontDestroyOnLoad(_player);
    }

    private void ConstrainMovement()
    {
        // constrain player rigidbody movement X and Y
        Rigidbody2D playerRigidbody = _player.GetComponent<Rigidbody2D>();
        playerRigidbody.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezePositionY;
    }

    private void ReleaseMovementConstraints()
    {
        Rigidbody2D playerRigidbody = _player.GetComponent<Rigidbody2D>();
        playerRigidbody.constraints = RigidbodyConstraints2D.None | RigidbodyConstraints2D.FreezeRotation;
    }

    private void FindAndSetSpawnPoint()
    {
        _spawnPointObject = GameObject.FindGameObjectWithTag("SpawnPoint");
        if (_spawnPointObject != null)
        {
            _spawnPosition = _spawnPointObject.transform.position;
            Debug.Log("Spawn point found.");
        }
        else
        {
            Debug.LogWarning("Spawn point not found. Using default spawn position.");
            _spawnPosition = _defaultSpawnPosition;
        }
    }
}
