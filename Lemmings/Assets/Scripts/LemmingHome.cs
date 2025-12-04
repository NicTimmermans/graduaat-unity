using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LemmingHome : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI _scoreDisplay;
    [SerializeField]
    private Image _scoreImage;

    private void Start()
    {
        _scoreImage.sprite = GameManager.Instance.GameSettings.ScoreIcon;
    }

    public void UpdateScore(int score, LevelCompleteState state)
    {
        _scoreDisplay.text = score.ToString();
        switch (state)
        {
            case LevelCompleteState.Incomplete:
                _scoreImage.color = GameManager.Instance.GameSettings.IncompleteColor;
                break;
            case LevelCompleteState.Bronze:
                _scoreImage.color = GameManager.Instance.GameSettings.BronzeColor;
                break;
            case LevelCompleteState.Silver:
                _scoreImage.color = GameManager.Instance.GameSettings.SilverColor;
                break;
            case LevelCompleteState.Gold:
                _scoreImage.color = GameManager.Instance.GameSettings.GoldColor;
                break;
            default:
                break;
        }
    }

}
