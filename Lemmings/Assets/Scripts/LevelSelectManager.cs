using System.Collections.Generic;
using UnityEngine;

public class LevelSelectManager : MonoBehaviour
{
    [SerializeField]
    private GameObject _levelCardPrefab;
    [SerializeField]
    private Transform _levelCardParent;
    [SerializeField]
    private GameObject _startScreen;

    private void Start()
    {
        if (GameManager.Instance != null && GameManager.Instance.SaveDataLoaded)
        {
            LoadLevels(GameManager.Instance.Levels, GameManager.Instance.GameSettings);
        }
        if (InputManager.Instance != null)
        {
            InputManager.Instance.SetLevelSelectInput(true);
        }
    }
    private void LoadLevels(List<LevelData> Leveldata, GameSettings gameSettings)
    {
        foreach (LevelData level in Leveldata)
        {
            GameObject obj = Instantiate(_levelCardPrefab, _levelCardParent);
            obj.GetComponent<LevelCard>().DisplayLevel(level, gameSettings);
        }
    }
    public void ShowLevels()
    {
        _startScreen.SetActive(false);
    }
    public void ResetSaveData()
    {
        GameManager.Instance.ResetSaveData();
        List<GameObject> cards = new List<GameObject>();
        foreach (Transform child in _levelCardParent)
        {
            cards.Add(child.gameObject);
        }
        foreach (GameObject obj in cards)
        {
            Destroy(obj);
        }
        LoadLevels(GameManager.Instance.Levels, GameManager.Instance.GameSettings);
    }
}
