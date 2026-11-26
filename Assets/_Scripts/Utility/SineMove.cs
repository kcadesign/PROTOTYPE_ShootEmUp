using UnityEngine;

public class SineMove : MonoBehaviour
{
    private Vector3 _position;
    private float _movementTime;

    public float VerticalFrequency = 1.0f;
    public float VerticalMagnitude = 1.0f;
    public float HorizontalFrequency = 1.0f;
    public float HorizontalMagnitude = 1.0f;

    public bool _pauseMovement = false;

    private void Awake()
    {
        _position = transform.position;
    }

    private void FixedUpdate()
    {
        if (_pauseMovement)
        {
            return;
        }

        _movementTime += Time.fixedDeltaTime;
        Move();
    }

    private void Move()
    {
        transform.position = _position + new Vector3(
            Mathf.Sin(_movementTime * HorizontalFrequency) * HorizontalMagnitude,
            Mathf.Sin(_movementTime * VerticalFrequency) * VerticalMagnitude,
            0f);
    }

    public void PauseMovement()
    {
        _pauseMovement = true;
    }

    public void ResumeMovement()
    {
        _pauseMovement = false;
    }
}

