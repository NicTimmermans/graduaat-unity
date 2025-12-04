using UnityEngine;

public class LemmingPart : MonoBehaviour
{
    protected Lemming _lemming;

    public void InjectLemming(Lemming lemming)
    {
        _lemming = lemming;
    }
}
