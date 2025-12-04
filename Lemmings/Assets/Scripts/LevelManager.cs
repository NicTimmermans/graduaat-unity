using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LevelManager : MonoBehaviour
{

    public Transform LemmingContainer;
    public LemmingSpawner LemmingSpawner;
    public LemmingHome LemmingHome;
    public PowerUpManager PowerUpManager;
    public LevelFrame LevelFrame;
    public LevelMenu LevelMenu;

    private List<Lemming> _activeLemmings = new List<Lemming>();

    private int _savedLemmings = 0;

    private void Start()
    {
        GameManager.Instance.SetCurrentLevel(this);
        LevelFrame.StartShowLevelScope();
    }
    public void StartLevel()
    {
        PowerUpManager.ToggleToolbar(true);
        LemmingSpawner.StartSpawning();
    }
    public void PushNewLemming(Lemming lemming)
    {
        _activeLemmings.Add(lemming);
    }

    public void KillLemming(Lemming lemming)
    {
        _activeLemmings.Remove(lemming);
        Destroy(lemming.gameObject);
        CheckLevelComplete();
    }
    public void SaveLemming(Lemming lemming)
    {
        _savedLemmings++;
        _activeLemmings.Remove(lemming);
        Destroy(lemming.gameObject);
        LemmingHome.UpdateScore(_savedLemmings, GetCurrentCompleteLevel());
        CheckLevelComplete();
    }

    public void CheckLevelComplete()
    {
        if (LemmingSpawner.IsSpawning)
        {
            return;
        }
        if (_activeLemmings.Count == 0)
        {
            CompleteLevel();
        }
    }

    private void CompleteLevel()
    {
        DisplayLevelResult(GetCurrentCompleteLevel());
    }
    private LevelCompleteState GetCurrentCompleteLevel()
    {
        if (_savedLemmings >= GameManager.Instance.CurrentLevelData.TargetGold)
        {
            return LevelCompleteState.Gold;
        }
        else if (_savedLemmings >= GameManager.Instance.CurrentLevelData.TargetSilver)
        {
            return LevelCompleteState.Silver;
        }
        else if (_savedLemmings >= GameManager.Instance.CurrentLevelData.TargetBronze)
        {
            return LevelCompleteState.Bronze;
        }
        else
        {
            return LevelCompleteState.Incomplete;
        }
    }

    private void DisplayLevelResult(LevelCompleteState completeState)
    {
        GameManager.Instance.RegisterResult(completeState);
        LevelMenu.ShowGameResult(_savedLemmings, completeState);
        InputManager.Instance.SetLevelInput(false);
    }

    public void KillAll()
    {
        LemmingSpawner.StopSpawning();
        List<Lemming> lemmings = _activeLemmings.ToList();
        if (lemmings.Count == 0)
        {
            CheckLevelComplete();
        }
        else
        {
            foreach (Lemming lemming in lemmings)
            {
                lemming.KillLemming();
            }
        }
    }

}
