using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelCard : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI _levelName;
    [SerializeField]
    private Image _bronzeIcon;
    [SerializeField]
    private Image _silverIcon;
    [SerializeField]
    private Image _goldIcon;
    [SerializeField]
    private Image _bronzeIconOutline;
    [SerializeField]
    private Image _silverIconOutline;
    [SerializeField]
    private Image _goldIconOutline;
    [SerializeField]
    private TextMeshProUGUI _bronzeTarget;
    [SerializeField]
    private TextMeshProUGUI _silverTarget;
    [SerializeField]
    private TextMeshProUGUI _goldTarget;

    private LevelData _levelData;


    public void DisplayLevel(LevelData levelData, GameSettings gameSettings)
    {
        _levelData = levelData;

        _levelName.text = _levelData.LevelName;
        _bronzeTarget.text = _levelData.TargetBronze.ToString();
        _silverTarget.text = _levelData.TargetSilver.ToString();
        _goldTarget.text = _levelData.TargetGold.ToString();

        _bronzeIcon.sprite = gameSettings.ScoreIcon;
        _silverIcon.sprite = gameSettings.ScoreIcon;
        _goldIcon.sprite = gameSettings.ScoreIcon;
        _bronzeIconOutline.sprite = gameSettings.ScoreIcon;
        _silverIconOutline.sprite = gameSettings.ScoreIcon;
        _goldIconOutline.sprite = gameSettings.ScoreIcon;


        _bronzeIcon.color = levelData.SaveData.EasyCompletion >= LevelCompleteState.Bronze || levelData.SaveData.HardCompletion >= LevelCompleteState.Bronze ? gameSettings.BronzeColor : gameSettings.IncompleteColor;
        _silverIcon.color = levelData.SaveData.EasyCompletion >= LevelCompleteState.Silver || levelData.SaveData.HardCompletion >= LevelCompleteState.Silver ? gameSettings.SilverColor : gameSettings.IncompleteColor;
        _goldIcon.color = levelData.SaveData.EasyCompletion >= LevelCompleteState.Gold || levelData.SaveData.HardCompletion >= LevelCompleteState.Gold ? gameSettings.GoldColor : gameSettings.IncompleteColor;

        _bronzeIconOutline.color = levelData.SaveData.HardCompletion >= LevelCompleteState.Bronze ? gameSettings.OutlineColor : new Color(0, 0, 0, 0);
        _silverIconOutline.color = levelData.SaveData.HardCompletion >= LevelCompleteState.Silver ? gameSettings.OutlineColor : new Color(0, 0, 0, 0);
        _goldIconOutline.color = levelData.SaveData.HardCompletion >= LevelCompleteState.Gold ? gameSettings.OutlineColor : new Color(0, 0, 0, 0);
    }

    public void StartLevelEasy()
    {
        GameManager.Instance.StartLevel(_levelData, Difficulty.Easy);
    }
    public void StartLevelHard()
    {
        GameManager.Instance.StartLevel(_levelData, Difficulty.Hard);
    }
}
