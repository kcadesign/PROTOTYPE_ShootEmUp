using System;
using Unity.Cinemachine;
using UnityEngine;

public class FindCameraTarget : MonoBehaviour
{
    public static event Action<GameObject> OnCameraTargetFound;

    private GameObject _targetObject;
    private CinemachineCamera _cinemachineCamera;

    private void Awake()
    {
        _cinemachineCamera = GetComponent<CinemachineCamera>();
    }

    private void OnEnable()
    {
        //SceneController.OnLevelLoaded += SceneController_OnLevelLoaded;
        HandleGameState.OnGameStateChanged += HandleGameState_OnGameStateChanged;
    }

    private void OnDisable()
    {
        //SceneController.OnLevelLoaded -= SceneController_OnLevelLoaded;
        HandleGameState.OnGameStateChanged -= HandleGameState_OnGameStateChanged;
    }



    //private void SceneController_OnLevelLoaded()
    //{
    //    if (_targetObject == null)
    //    {
    //        Debug.Log("Target object not set. Attempting to find player by tag.");
    //        _targetObject = GameObject.FindGameObjectWithTag("Player");
    //        if (_targetObject != null)
    //        {
    //            Debug.Log("Player found. Setting camera target.");
    //            SetCameraTarget(_targetObject);
    //        }
    //        else
    //        {
    //            Debug.LogWarning("Player not found. Camera target will not be set.");
    //        }
    //        return;
    //    }
    //    else
    //    {
    //        Debug.Log("Target object already set. Updating camera target.");
    //        SetCameraTarget(_targetObject);
    //    }
    //}

    private void HandleGameState_OnGameStateChanged(HandleGameState.GameState state)
    {
        if (state == HandleGameState.GameState.Gameplay)
        {
            if (_targetObject == null)
            {
                Debug.Log("Target object not set. Attempting to find player by tag.");
                _targetObject = GameObject.FindGameObjectWithTag("Player");
                if (_targetObject != null)
                {
                    Debug.Log("Player found. Setting camera target.");
                    SetCameraTarget(_targetObject);
                }
                else
                {
                    Debug.LogWarning("Player not found. Camera target will not be set.");
                }
                return;
            }
            else
            {
                Debug.Log("Target object already set. Updating camera target.");
                SetCameraTarget(_targetObject);
            }
        }
    }

    private void SetCameraTarget(GameObject targetObject)
    {
        if (_cinemachineCamera != null && targetObject != null)
        {
            _cinemachineCamera.LookAt = targetObject.transform;
            _cinemachineCamera.Follow = targetObject.transform;
            OnCameraTargetFound?.Invoke(targetObject);
        }
        else if (_cinemachineCamera == null)
        {
            Debug.LogWarning("Cinemachine Camera is null.");
        }
        else if (targetObject == null)
        {
            Debug.LogWarning("Target object is null.");
        }
    }

    public GameObject GetCameraTarget()
    {
        return _targetObject;
    }
}
