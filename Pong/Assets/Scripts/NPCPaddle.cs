using UnityEngine;

public class NPCPaddle : Paddle
{
    [SerializeField]
    private float _offset;
    private void FixedUpdate()
    {
        if (GameManager.Instance.CurrentGameState == GameState.Game)
        {

            UpdateMovement();
        }
    }
    private void UpdateMovement()
    {
        Ball ball = GameManager.Instance.Ball;
        if (ball.GetVelocity().x < 0.0f)
        {
            MoveTowardsPositionY(ball.gameObject.transform.position.y);
        }
        else
        {
            MoveTowardsPositionY(0.0f);
        }
    }
    public void MoveTowardsPositionY(float value)
    {
        float diff = Mathf.Abs(value - gameObject.transform.position.y);
        if (Mathf.Abs(value - gameObject.transform.position.y) > _offset)
        {
            if (gameObject.transform.position.y < value)
            {
                MovePaddle(Vector2.up);
            }
            else if (gameObject.transform.position.y > value)
            {
                MovePaddle(Vector2.down);
            }
            else
            {
                MovePaddle(Vector2.zero);
            }
        }
    }
    public override void SetDifficulty(DifficultySettings settings)
    {
        _bounceAccelerationMagnitude = settings.BounceAccelerationMagnitude;
        _moveSpeed = settings.NPCSpeed;
        _offset = settings.NPCOffset;
    }
}
