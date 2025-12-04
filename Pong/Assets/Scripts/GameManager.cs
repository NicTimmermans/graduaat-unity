using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public bool IsDebug = false;

    public Paddle PlayerPaddle;
    public Paddle NPCPaddle;
    public Ball Ball;

    public int MaxScore;
    private int _playerScore;
    private int _nPCScore;

    public GameState CurrentGameState = GameState.Start;
    public Difficulty CurrentDifficulty = Difficulty.Easy;

    public DifficultySettings Easy;
    public DifficultySettings Medium;
    public DifficultySettings Hard;


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    private void Start()
    {
        UIManager.Instance.DisplayUI();
    }
    public void StartMatch()
    {
        ResetMatch();
        StartGame();
    }
    private void ResetMatch()
    {
        _playerScore = 0;
        _nPCScore = 0;
        UIManager.Instance.UpdateScore(_playerScore, _nPCScore);
    }

    private void StartGame()
    {
        ClearGame();
        Ball.StartBall();
    }
    public void ClearGame()
    {
        PlayerPaddle.Reset();
        NPCPaddle.Reset();
        Ball.ResetBall();
    }

    public void ScorePoint(bool IsNPCGoal)
    {
        if (IsNPCGoal)
        {
            _playerScore++;
        }
        else
        {
            _nPCScore++;
        }
        UIManager.Instance.UpdateScore(_playerScore, _nPCScore);

        if (_playerScore >= MaxScore || _nPCScore >= MaxScore)
        {
            EndMatch();
        }
        else
        {
            StartGame();
        }

    }
    private void EndMatch()
    {
        Ball.ResetBall();
        UIManager.Instance.SetResultText(_playerScore > _nPCScore);
        ChangeGameState(GameState.Result);
    }
    public void SetDifficulty(Difficulty difficulty)
    {
        DifficultySettings settings = GetCurrentDifficultySettings(difficulty);
        MaxScore = settings.MaxScore;
        PlayerPaddle.SetDifficulty(settings);
        NPCPaddle.SetDifficulty(settings);
        Ball.SetDifficulty(settings);
        ChangeGameState(GameState.Game);
    }
    public DifficultySettings GetCurrentDifficultySettings(Difficulty difficulty)
    {
        DifficultySettings settings;
        switch (difficulty)
        {
            case Difficulty.Easy:
                settings = Easy;
                break;
            case Difficulty.Medium:
                settings = Medium;
                break;
            case Difficulty.Hard:
                settings = Hard;
                break;
            default:
                settings = Easy;
                break;
        }
        return settings;
    }
    public void ChangeGameState(GameState state)
    {
        if (state == CurrentGameState)
        {
            return;
        }

        CurrentGameState = state;
        if (CurrentGameState == GameState.Game)
        {
            StartMatch();
        }
        UIManager.Instance.DisplayUI();
    }

}
