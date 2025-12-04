using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;

    private Vector2 _direction = Vector2.zero;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            EscapePressed();
        }
        if (Input.GetKey(KeyCode.UpArrow))
        {
            _direction = Vector2.up;
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            _direction = Vector2.down;
        }
        else
        {
            _direction = Vector2.zero;
        }
    }
    private void FixedUpdate()
    {
        if (GameManager.Instance.CurrentGameState == GameState.Game && _direction != Vector2.zero)
        {
            GameManager.Instance.PlayerPaddle.MovePaddle(_direction);
        }
    }
    private void EscapePressed()
    {
        if (GameManager.Instance.CurrentGameState == GameState.Start)
        {
            Application.Quit();
        }
        else
        {
            GameManager.Instance.ClearGame();
            GameManager.Instance.ChangeGameState(GameState.Start);
        }
    }
}
