using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[CreateAssetMenu(fileName = "GameSettings", menuName = "Scriptable Objects/GameSettings")]
public class GameSettings : ScriptableObject
{
    public string LevelSelectScene;

    public Color32 IncompleteColor;
    public Color32 BronzeColor;
    public Color32 SilverColor;
    public Color32 GoldColor;
    public Color32 OutlineColor;

    public Sprite ScoreIcon;
    public Sprite GuardIcon;
    public Sprite UmbrellaIcon;
    public Sprite ClimbIcon;
    public Sprite AcidShieldIcon;
    public Sprite DeathIcon;
    public Sprite QuestionmarkIcon;
}
