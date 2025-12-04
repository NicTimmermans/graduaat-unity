using UnityEngine;

public class LemmingAnimation : LemmingPart
{
    public void OnDyingComplete()
    {
        GameManager.Instance.CurrentLevel.KillLemming(_lemming);
    }
    public void OnEnteringComplete()
    {
        GameManager.Instance.CurrentLevel.SaveLemming(_lemming);
    }
}
