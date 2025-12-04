using UnityEngine;

public class InputManager : MonoBehaviour
{

    public static InputManager Instance;

    private bool _levelInput = false;
    private bool _levelSelectInput = false;

    private bool _scrollLeft;
    private bool _scrollRight;
    void Awake()
    {
        if (Instance == null)
        {
            DontDestroyOnLoad(gameObject);
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }
    private void Update()
    {
        if (_levelSelectInput)
        {
            if (Input.GetKey("escape"))
            {
                GameManager.Instance.CloseApplication();
            }
        }
        if (_levelInput)
        {
            if (Input.GetKey("left") || Input.GetKey("a") || Input.GetKey("q"))
            {
                _scrollLeft = true;
            }
            else
            {
                _scrollLeft = false;
            }
            if (Input.GetKey("right") || Input.GetKey("d"))
            {
                _scrollRight = true;
            }
            else
            {
                _scrollRight = false;
            }
            GameManager.Instance.CurrentLevel.LevelFrame.SetScrollInput(_scrollLeft, _scrollRight);
        }
    }

    public void SetLevelInput(bool enabled)
    {
        _levelInput = enabled;
    }
    public void SetLevelSelectInput(bool enabled)
    {
        _levelSelectInput = enabled;
    }
}
