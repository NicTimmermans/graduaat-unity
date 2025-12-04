using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SaveData
{
    public List<LevelSaveData> SaveDataList;

    public SaveData(List<LevelSaveData> data)
    {
        SaveDataList = data;
    }
}
