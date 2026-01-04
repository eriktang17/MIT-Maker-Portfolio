using System;
using UnityEngine;

[Serializable]
public class SaveData
{
    public Vector2 lastSavePosition;
    public string saveSceneName;  // which scene to load into
    public bool mossKnightDefeated;
    public bool hasSpear;
}