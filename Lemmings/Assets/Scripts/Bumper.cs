using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Bumper : LemmingPart
{
    private Collider2D _collider;
    [SerializeField]
    private float _colliderOffset;

    private int _wallCount = 0;
    private Coroutine _bumpRoutine;

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
    }
    private void Start()
    {
        _collider.offset = new Vector2(_colliderOffset * _lemming.MoveDirection, _collider.offset.y);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Terrain")
        {
            _wallCount++;
        }

        if (_lemming.MovementState == MovementState.Climbing)
        {
            return;
        }
        else if (_lemming.MovementState == MovementState.Walking && collision.gameObject.tag == "Terrain")
        {
            if (_lemming.PowerUpState == PowerUp.Climb)
            {
                _lemming.StartClimbing();
            }
            else
            {
                if (_bumpRoutine == null)
                {
                    _bumpRoutine = StartCoroutine(Bump());
                }
            }
        }
        else if (_lemming.MovementState == MovementState.Walking && collision.gameObject.tag == "Guard")
        {
            if (_bumpRoutine == null)
            {
                _bumpRoutine = StartCoroutine(Bump());
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Terrain")
        {
            _wallCount--;
        }

        if (_lemming.MovementState == MovementState.Climbing && _wallCount == 0)
        {
            _lemming.FinishClimbing();
        }
    }
    IEnumerator Bump()
    {
        float direction = _lemming.MoveDirection * -1f;
        _lemming.SetMoveDirection(direction);
        _collider.offset = new Vector2(_colliderOffset * direction, _collider.offset.y);
        yield return 0;
        _bumpRoutine = null;

    }
    private void StopBumpRoutine()
    {
        if (_bumpRoutine != null)
        {
            StopCoroutine(_bumpRoutine);
        }
        _bumpRoutine = null;
    }
    public bool IsColliding()
    {
        return _wallCount > 0;
    }
    public void ForceCheckCollision()
    {
        if (_wallCount > 0)
        {
            if (_bumpRoutine == null)
            {
                _bumpRoutine = StartCoroutine(Bump());
            }
        }
    }
}
