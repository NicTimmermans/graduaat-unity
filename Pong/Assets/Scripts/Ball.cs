using UnityEngine;

public class Ball : MonoBehaviour
{
    private Rigidbody2D _rb;
    [SerializeField]
    private float _startingSpeed = 8f;
    [SerializeField]
    private float _conventionalDirectionOffset = 0.2f;

    private float _currentStableSpeed;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    [ContextMenu("ResetBall")]
    public void ResetBall()
    {
        _rb.linearVelocity = Vector2.zero;
        gameObject.transform.position = Vector2.zero;
        _currentStableSpeed = 0f;

    }
    public void StartBall()
    {
        Invoke(nameof(SetRandomTragectory), 1f);
    }
    private void SetRandomTragectory()
    {
        Vector2 velocity = Vector2.zero;
        velocity.x = Random.value < 0.5f ? -1f : 1f;
        velocity.y = Random.value < 0.5f ? Random.Range(-1f, -0.5f) : Random.Range(1f, 0.5f);
        _rb.linearVelocity = velocity.normalized;
        AddSpeed(_startingSpeed);
    }

    public void AddSpeed(float magintude)
    {
        _currentStableSpeed += magintude;
        _rb.linearVelocity = ConventionalizeDirection(_rb.linearVelocity) * _currentStableSpeed;
        if (GameManager.Instance.IsDebug)
        {
            LogInfo();
        }
    }
    public Vector2 ConventionalizeDirection(Vector2 direction)
    {
        Vector2 pushDirection = Vector2.zero;
        if (Mathf.Abs(direction.normalized.x) < _conventionalDirectionOffset || Mathf.Abs(direction.normalized.y) < _conventionalDirectionOffset)
        {
            pushDirection = new Vector2(direction.normalized.x < 0f ? -1f : 1f, direction.normalized.y < 0f ? -1f : 1f);
            if (GameManager.Instance.IsDebug)
            {
                Debug.Log($"UnconventionalDirection: {direction.normalized}");
                Debug.Log($"ConventionalDirection: {(direction.normalized + pushDirection).normalized}");
            }
        }
        return (direction.normalized + pushDirection).normalized;
    }
    public Vector2 GetVelocity()
    {
        return _rb.linearVelocity;
    }
    public void SetDifficulty(DifficultySettings settings)
    {
        _startingSpeed = settings.BallStartSpeed;
    }

    [ContextMenu("LogInfo")]
    public void LogInfo()
    {
        Debug.Log($"speed: {_rb.linearVelocity.magnitude}");
        Debug.Log($"velocity: {_rb.linearVelocity}");

    }



}
