using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [SerializeField]
    private GameObject _MenuCanvas, _scoreCanvas, _startPanel, _difficultyPanel, _resultPanel;

    [SerializeField]
    private TextMeshProUGUI _playerScore, _npcScore, _resultText;
    [SerializeField]
    private string _winText, _loseText;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    public void UpdateScore(int playerScore, int npcScore)
    {
        _playerScore.text = playerScore.ToString();
        _npcScore.text = npcScore.ToString();
    }
    public void SetResultText(bool win)
    {
        _resultText.text = win ? _winText : _loseText;
        _resultText.color = win ? Color.green : Color.red;
    }

    public void DisplayUI()
    {
        GameState state = GameManager.Instance.CurrentGameState;
        _MenuCanvas.SetActive(state == GameState.Start || state == GameState.DifficultySelection);
        _scoreCanvas.SetActive(state == GameState.Game || state == GameState.Result);
        _startPanel.SetActive(state == GameState.Start);
        _difficultyPanel.SetActive(state == GameState.DifficultySelection);
        _resultPanel.SetActive(state == GameState.Result);
    }

    public void StartButtonClick()
    {
        GameManager.Instance.ChangeGameState(GameState.DifficultySelection);
    }
    public void DifficultyButtonClick(Difficulty difficulty)
    {
        GameManager.Instance.SetDifficulty(difficulty);
        GameManager.Instance.ChangeGameState(GameState.Game);
    }
    public void MenuButtonClick()
    {
        GameManager.Instance.ChangeGameState(GameState.Start);
    }
    public void RestartButtonClick()
    {
        GameManager.Instance.ChangeGameState(GameState.Game);
    }
}
