using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public List<LevelData> Levels;
    public LevelData CurrentLevelData { get; private set; }
    public LevelManager CurrentLevel { get; private set; }
    public bool SaveDataLoaded { get; private set; } = false;

    public GameSettings GameSettings;
    public Difficulty CurrentDifficulty = Difficulty.Easy;

    [SerializeField]
    private string _saveDataFileName = "/savedata.json";

    void Awake()
    {
        //CurrentLevelData = Levels[0];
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

    private void Start()
    {
        InitSaveData();
        LoadScene("LevelSelectScene");
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void SetCurrentLevel(LevelManager levelManager)
    {
        CurrentLevel = levelManager;
        InputManager.Instance.SetLevelInput(true);
    }
    public void SetCurrentLevelData(LevelData data)
    {
        CurrentLevelData = data;
    }
    public LevelDataSet GetCurrentDataSet()
    {
        switch (CurrentDifficulty)
        {
            case Difficulty.Hard:
                return CurrentLevelData.HardDataSet;
            case Difficulty.Easy:
            default:
                return CurrentLevelData.EasyDataSet;
        }
    }
    public void RegisterResult(LevelCompleteState completeState)
    {
        switch (CurrentDifficulty)
        {
            case Difficulty.Easy:
                if (CurrentLevelData.SaveData.EasyCompletion < completeState)
                {
                    CurrentLevelData.SaveData.EasyCompletion = completeState;
                }
                break;
            case Difficulty.Hard:
                if (CurrentLevelData.SaveData.HardCompletion < completeState)
                {
                    CurrentLevelData.SaveData.HardCompletion = completeState;
                }
                break;
            default:
                break;
        }
        SaveGame();
    }

    public void StartLevel(LevelData levelData, Difficulty difficulty)
    {
        CurrentLevelData = levelData;
        CurrentDifficulty = difficulty;
        InputManager.Instance.SetLevelSelectInput(false);
        LoadScene(CurrentLevelData.SceneName);
    }

    private void InitSaveData()
    {
        SaveData data = GetSaveData();
        if (data != null)
        {
            LoadSaveData(data.SaveDataList);
        }
        else
        {
            ResetSaveData();
        }
        SaveDataLoaded = true;
    }
    private void LoadSaveData(List<LevelSaveData> saveDataList)
    {
        Dictionary<string, LevelSaveData> saveData = new Dictionary<string, LevelSaveData>();
        foreach (LevelSaveData data in saveDataList)
        {
            saveData.Add(data.Key, data);
        }
        foreach (LevelData level in Levels)
        {
            if (saveData.ContainsKey(level.SceneName))
            {
                level.SaveData = saveData[level.SceneName];
            }
        }
    }
    private List<LevelSaveData> CreateSaveData()
    {
        List<LevelSaveData> saveDataList = new List<LevelSaveData>();
        foreach (LevelData level in Levels)
        {
            LevelSaveData savedata = level.SaveData;
            savedata.Key = level.SceneName;
            saveDataList.Add(savedata);
        }
        return saveDataList;

    }
    private void SaveGame()
    {
        List<LevelSaveData> saveDataList = CreateSaveData();
        SaveData data = new SaveData(saveDataList);
        string txt = JsonUtility.ToJson(data);
        File.WriteAllText(Application.persistentDataPath + _saveDataFileName, txt);

    }
    private SaveData GetSaveData()
    {
        try
        {
            string path = Application.persistentDataPath + _saveDataFileName;
            string jsonData = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(jsonData);
            return data;
        }
        catch
        {
            return null;
        }


    }
    public void ResetSaveData()
    {
        foreach (LevelData level in Levels)
        {
            level.SaveData.EasyCompletion = LevelCompleteState.Incomplete;
            level.SaveData.HardCompletion = LevelCompleteState.Incomplete;
        }
        SaveGame();
    }
    public void CloseApplication()
    {
        Application.Quit();
    }
}
