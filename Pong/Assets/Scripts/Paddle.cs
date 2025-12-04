using UnityEngine;

public class Paddle : MonoBehaviour
{
    protected Rigidbody2D _rb;
    [SerializeField]
    protected Vector3 _startPosition = Vector3.zero;
    [SerializeField]
    protected float _moveSpeed = 15f;
    [SerializeField]
    protected float _bounceAccelerationMagnitude = 0.2f;
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }
    public void Reset()
    {
        gameObject.transform.position = _startPosition;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Ball ball = collision.gameObject.GetComponent<Ball>();

        if (ball != null)
        {

            ball.AddSpeed(_bounceAccelerationMagnitude);
        }
    }
    public void MovePaddle(Vector2 direction)
    {
        _rb.AddForce(direction.normalized * _moveSpeed);
    }
    public virtual void SetDifficulty(DifficultySettings settings)
    {
        _bounceAccelerationMagnitude = settings.BounceAccelerationMagnitude;
        gameObject.transform.localScale = settings.PlayerPaddleSize;
    }

    [ContextMenu("SetStartPosition")]
    public void SetStartPosition()
    {
        _startPosition = transform.position;
    }
}
