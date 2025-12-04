using System;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Scriptable Objects/LevelData")]
public class LevelData : ScriptableObject
{
    public string SceneName;
    public string LevelName;

    public LevelSaveData SaveData;

    public LevelDataSet EasyDataSet;
    public LevelDataSet HardDataSet;

    public int TargetBronze;
    public int TargetSilver;
    public int TargetGold;
    public int SpawnAmount;
}
