using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LemmingDisplay : MonoBehaviour
{
    [SerializeField]
    private Animator _animator;
    [SerializeField]
    private Image _iconImage;
    [SerializeField]
    private TextMeshProUGUI _counter;


    private void Start()
    {
        _counter.gameObject.SetActive(false);
    }
    public AnimationState CurrentAnimationState { get; private set; }

    public void SetAnimationState(AnimationState animationState)
    {
        if (animationState == CurrentAnimationState) { return; }

        CurrentAnimationState = animationState;

        switch (CurrentAnimationState)
        {
            case AnimationState.Entering:
                _animator.SetBool("IsEntering", true);
                break;
            case AnimationState.Walking:
                _animator.SetBool("IsGuarding", false);
                _animator.SetBool("IsFalling", false);
                _animator.SetBool("IsGliding", false);
                _animator.SetBool("IsClimbing", false);
                break;
            case AnimationState.Guarding:
                _animator.SetBool("IsGuarding", true);
                break;
            case AnimationState.Falling:
                _animator.SetBool("IsFalling", true);
                break;
            case AnimationState.FallingFast:
                break;
            case AnimationState.Gliding:
                _animator.SetBool("IsGliding", true);
                break;
            case AnimationState.Climbing:
                _animator.SetBool("IsClimbing", true);
                break;
            case AnimationState.Dying:
                _animator.SetBool("IsDying", true);
                break;
            default:
                break;
        }

    }

    public void UpdateIcon(Sprite sprite)
    {
        _iconImage.gameObject.SetActive(sprite != null);
        _iconImage.sprite = sprite;
    }
    public void SetCounter(bool enabled, Color color)
    {
        _counter.gameObject.SetActive(enabled);
        _counter.color = color;
    }
    public void UpdateCounter(string count)
    {
        _counter.text = count;
    }
}
