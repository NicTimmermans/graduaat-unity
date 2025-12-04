using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelMenu : MonoBehaviour
{
    [SerializeField]
    private GameObject _levelMenuCanvas;
    [SerializeField]
    private Image _scoreIcon;
    [SerializeField]
    private TextMeshProUGUI _resultText;
    [SerializeField]
    private TextMeshProUGUI _lemmingsSavedText;

    private void Start()
    {

    }

    public void ShowGameResult(int score, LevelCompleteState completeState)
    {
        _levelMenuCanvas.SetActive(true);
        _scoreIcon.sprite = GameManager.Instance.GameSettings.ScoreIcon;
        _lemmingsSavedText.text = $"Lemmings saved: {score}";
        _resultText.color = completeState == LevelCompleteState.Incomplete ? Color.red : Color.green;
        _resultText.text = completeState == LevelCompleteState.Incomplete ? "Level Failed" : "Level Completed";
        switch (completeState)
        {
            case LevelCompleteState.Incomplete:
                _scoreIcon.color = GameManager.Instance.GameSettings.IncompleteColor;
                break;
            case LevelCompleteState.Bronze:
                _scoreIcon.color = GameManager.Instance.GameSettings.BronzeColor;
                break;
            case LevelCompleteState.Silver:
                _scoreIcon.color = GameManager.Instance.GameSettings.SilverColor;
                break;
            case LevelCompleteState.Gold:
                _scoreIcon.color = GameManager.Instance.GameSettings.GoldColor;
                break;
            default:
                break;
        }
    }

    public void ReturnToLevelSelect()
    {
        GameManager.Instance.LoadScene(GameManager.Instance.GameSettings.LevelSelectScene);
    }
    public void ReplayLevel()
    {
        GameManager.Instance.LoadScene(GameManager.Instance.CurrentLevelData.SceneName);
    }

}
