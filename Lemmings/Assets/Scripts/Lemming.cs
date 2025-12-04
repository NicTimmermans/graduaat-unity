using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Lemming : MonoBehaviour
{
    [SerializeField]
    private List<LemmingPart> _parts = new List<LemmingPart>();
    [SerializeField]
    private GroundDetection _grondDetection;
    [SerializeField]
    private Bumper _bumper;
    [SerializeField]
    private LemmingDisplay _lemmingDisplay;
    [SerializeField]
    private GameObject _guardCollider;
    [SerializeField]
    private Transform _animationContainer;
    [SerializeField]
    private float _climbFinisherWaitTime = 0.5f;

    public bool IsGrounded { get; private set; } = false;
    public float MoveDirection { get; private set; } = 1f;
    public MovementState MovementState { get; private set; } = MovementState.None;
    public PowerUp PowerUpState { get; private set; } = PowerUp.None;

    private float _fallTime = 0f;
    private bool _isBusy = false;
    private Vector2 _currentVelocity = Vector2.zero;
    private LevelDataSet _levelDataSet;

    private Coroutine _acidShieldRoutine;
    private Coroutine _climbFinisherRoutine;

    private Rigidbody2D _rb;
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        foreach (LemmingPart part in _parts)
        {
            part.InjectLemming(this);
        }
    }
    private void Start()
    {
        _levelDataSet = GameManager.Instance.GetCurrentDataSet();
        StartFalling(_levelDataSet.FallSpeed, MovementState.Falling, AnimationState.Falling);
    }
    private void FixedUpdate()
    {
        _rb.linearVelocity = _currentVelocity;
        if (MovementState == MovementState.Falling)
        {
            _fallTime += Time.deltaTime;
            if (_fallTime >= (1.3f / _levelDataSet.FallSpeed))
            {
                if (PowerUpState == PowerUp.Umbrella)
                {
                    StartFalling(_levelDataSet.GlideSpeed, MovementState.Gliding, AnimationState.Gliding);
                    _lemmingDisplay.UpdateIcon(null);
                }
                else
                {
                    StartFalling(_levelDataSet.FallFastSpeed, MovementState.FallingFast, AnimationState.FallingFast);
                }
            }
        }
        else if (MovementState == MovementState.FallingFast && PowerUpState == PowerUp.Umbrella)
        {
            StartFalling(_levelDataSet.GlideSpeed, MovementState.Gliding, AnimationState.Gliding);
            _lemmingDisplay.UpdateIcon(null);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_isBusy) { return; }

        if (collision.gameObject.tag == "Damage")
        {
            KillLemming();
        }
        else if (collision.gameObject.tag == "Home")
        {
            _isBusy = true;
            StopAcidShield();
            StartLemmingEnding(AnimationState.Entering);
        }
        else if (collision.gameObject.tag == "Acid" && PowerUpState != PowerUp.AcidShield)
        {
            KillLemming();
        }
    }

    private void OnMouseDown()
    {
        GameManager.Instance.CurrentLevel.PowerUpManager.GivePowerUpToLemming(this);
    }
    public void SetGrounded(bool isGrounded)
    {
        if (IsGrounded == isGrounded) { return; }

        IsGrounded = isGrounded;
        if (MovementState == MovementState.Walking && !IsGrounded)
        {
            StartFalling(_levelDataSet.FallSpeed, MovementState.Falling, AnimationState.Falling);
        }
        else if (MovementState == MovementState.Falling && IsGrounded)
        {
            StartWalking();
            _bumper.ForceCheckCollision();
        }
        else if (MovementState == MovementState.FallingFast && IsGrounded && !_isBusy)
        {
            KillLemming();
        }
        else if (MovementState == MovementState.Gliding && IsGrounded)
        {
            SetPowerUp(PowerUp.None);
            StartWalking();
            _bumper.ForceCheckCollision();
        }
    }
    private void CheckAcidFloor()
    {
        if (_grondDetection.IsOnAcid())
        {
            KillLemming();
        }
    }

    // Set Action: 
    //--------------------------------------------------
    public void SetMovementState(MovementState state)
    {
        if (MovementState == state) { return; }

        MovementState = state;
    }
    public void SetMoveDirection(float direction)
    {
        MoveDirection = direction;
        _animationContainer.localScale = new Vector3(MoveDirection, 1, 1);
        StartWalking();
    }
    private void StartWalking()
    {
        SetMovementState(MovementState.Walking);
        _lemmingDisplay.SetAnimationState(AnimationState.Walking);
        _currentVelocity = new Vector2(MoveDirection, 0f) * _levelDataSet.MovementSpeed;
    }

    private void StartFalling(float speed, MovementState movementState, AnimationState animationState)
    {
        SetMovementState(movementState);
        _lemmingDisplay.SetAnimationState(animationState);
        _fallTime = 0f;
        _currentVelocity = Vector2.down * speed;
    }
    public void StartClimbing()
    {
        SetMovementState(MovementState.Climbing);
        _lemmingDisplay.SetAnimationState(AnimationState.Climbing);
        _lemmingDisplay.UpdateIcon(null);
        _currentVelocity = Vector2.up * _levelDataSet.ClimbSpeed;
    }
    public void FinishClimbing()
    {
        if (_climbFinisherRoutine == null)
        {
            _climbFinisherRoutine = StartCoroutine(ClimbingFinisher(_climbFinisherWaitTime));
        }
    }
    public void CancelClimbing()
    {
        SetPowerUp(PowerUp.None);
        StartFalling(_levelDataSet.FallSpeed, MovementState.Falling, AnimationState.Falling);
    }
    private void StartStanding()
    {
        SetMovementState(MovementState.Standing);
        _currentVelocity = Vector2.zero;
    }

    private void StartGuarding()
    {
        StartStanding();
        _lemmingDisplay.SetAnimationState(AnimationState.Guarding);
        _guardCollider.SetActive(true);
    }
    private void StartLemmingEnding(AnimationState animationState)
    {
        StartStanding();
        _lemmingDisplay.SetAnimationState(animationState);
    }
    private void StartAcidShield()
    {
        _acidShieldRoutine = StartCoroutine(AcidShieldRoutine());
    }
    public void KillLemming()
    {
        if (_isBusy) { return; }

        _isBusy = true;
        StopClimbingFinisher();
        StartLemmingEnding(AnimationState.Dying);
    }


    // PowerUp: 
    //--------------------------------------------------
    public bool GivePowerUp(PowerUp powerUp)
    {
        if (_isBusy) { return false; }

        if (CanGivePowerUp(powerUp))
        {
            Debug.Log("Powerup Succesfull");
            SetPowerUp(powerUp);
            return true;
        }
        else
        {
            Debug.Log("Powerup Failed");
            return false;
        }

    }
    public bool CanGivePowerUp(PowerUp powerUp)
    {
        List<PowerUp> powerUps = new List<PowerUp>() { PowerUp.Death };
        List<MovementState> MovementStates = new List<MovementState>() { MovementState.Climbing, MovementState.Gliding };

        switch (powerUp)
        {
            case PowerUp.Guard:
                powerUps.Add(PowerUp.Guard);
                MovementStates.Add(MovementState.Falling);
                MovementStates.Add(MovementState.FallingFast);
                break;
            case PowerUp.Climb:
                powerUps.Add(PowerUp.Climb);
                powerUps.Add(PowerUp.Guard);
                break;
            case PowerUp.Umbrella:
                powerUps.Add(PowerUp.Umbrella);
                powerUps.Add(PowerUp.Guard);
                break;
            case PowerUp.AcidShield:
                powerUps.Add(PowerUp.Guard);
                powerUps.Add(PowerUp.AcidShield);
                break;
            case PowerUp.None:
            case PowerUp.Death:
            default:
                break;
        }
        if (powerUps.Any(x => x == PowerUpState) || MovementStates.Any(x => x == MovementState))
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    private void SetPowerUp(PowerUp powerUp)
    {
        if (PowerUpState == powerUp) { return; }

        StopAcidShield();
        PowerUpState = powerUp;

        GameSettings gameSettings = GameManager.Instance.GameSettings;

        switch (powerUp)
        {
            case PowerUp.Guard:
                _lemmingDisplay.UpdateIcon(null);
                StartGuarding();
                break;
            case PowerUp.AcidShield:
                _lemmingDisplay.UpdateIcon(gameSettings.AcidShieldIcon);
                StartAcidShield();
                break;
            case PowerUp.Death:
                _lemmingDisplay.UpdateIcon(null);
                KillLemming();
                break;
            case PowerUp.Umbrella:
                _lemmingDisplay.UpdateIcon(gameSettings.UmbrellaIcon);
                break;
            case PowerUp.Climb:
                _lemmingDisplay.UpdateIcon(gameSettings.ClimbIcon);
                break;
            case PowerUp.None:
            default:
                _lemmingDisplay.UpdateIcon(null);
                break;
        }
    }

    // Coroutines: 
    //--------------------------------------------------
    IEnumerator AcidShieldRoutine()
    {
        int currentAcidShieldCount = _levelDataSet.AcidShieldCount;
        _lemmingDisplay.SetCounter(true, Color.green);
        while (currentAcidShieldCount > 0)
        {
            _lemmingDisplay.UpdateCounter(currentAcidShieldCount.ToString());
            yield return new WaitForSeconds(1f);
            currentAcidShieldCount--;
        }
        _lemmingDisplay.UpdateCounter(currentAcidShieldCount.ToString());
        yield return new WaitForSeconds(0.5f);
        _lemmingDisplay.SetCounter(false, Color.green);
        SetPowerUp(PowerUp.None);
        CheckAcidFloor();
    }
    IEnumerator ClimbingFinisher(float waitTime)
    {
        _lemmingDisplay.SetAnimationState(AnimationState.Walking);
        _currentVelocity = new Vector2(MoveDirection, 0f) * 0.8f;
        yield return new WaitForSeconds(waitTime);
        SetPowerUp(PowerUp.None);
        StartWalking();
        _climbFinisherRoutine = null;
    }
    private void StopAcidShield()
    {
        if (_acidShieldRoutine != null)
        {
            StopCoroutine(_acidShieldRoutine);
            _acidShieldRoutine = null;
            _lemmingDisplay.SetCounter(false, Color.green);
            CheckAcidFloor();
        }
    }
    private void StopClimbingFinisher()
    {
        if (_climbFinisherRoutine != null)
        {
            StopCoroutine(_climbFinisherRoutine);
            _climbFinisherRoutine = null;
        }
    }


}
