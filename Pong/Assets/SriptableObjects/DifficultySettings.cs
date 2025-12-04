using UnityEngine;

[CreateAssetMenu(fileName = "DifficultySettings", menuName = "Scriptable Objects/DifficultySettings")]
public class DifficultySettings : ScriptableObject
{
    public int MaxScore;
    public float BallStartSpeed, BounceAccelerationMagnitude, NPCSpeed, NPCOffset;
    public Vector3 PlayerPaddleSize;
}
