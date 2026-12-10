using UnityEngine;

public class SineRotate : MonoBehaviour
{
    private Vector3 _angle;
    private float _movementTime;

    public float VerticalFrequency = 1.0f;
    public float VerticalMagnitude = 1.0f;
    public float HorizontalFrequency = 1.0f;
    public float HorizontalMagnitude = 1.0f;

    public bool _pauseRotation = false;

    private void Awake()
    {
        _angle = transform.rotation.eulerAngles;
    }

    private void FixedUpdate()
    {
        if (_pauseRotation)
        {
            return;
        }

        _movementTime += Time.fixedDeltaTime;
        Move();
    }

    private void Move()
    {
        transform.rotation = Quaternion.Euler(_angle + new Vector3
            (Mathf.Sin(_movementTime * HorizontalFrequency) * HorizontalMagnitude,
            Mathf.Sin(_movementTime * VerticalFrequency) * VerticalMagnitude,
            0f));
    }

    public void PauseRotation()
    {
        _pauseRotation = true;
    }

    public void ResumeRotation()
    {
        _pauseRotation = false;
    }
}
