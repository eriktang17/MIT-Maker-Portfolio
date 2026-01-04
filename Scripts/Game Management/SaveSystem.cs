using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private static string GetPath()
    {
        return Path.Combine(Application.persistentDataPath, "save_0.json");
    }

    public static void Save(SaveData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(GetPath(), json);
        Debug.Log($"Saved to {GetPath()}");
    }

    public static bool TryLoad(out SaveData data)
    {
        string path = GetPath();

        if (!File.Exists(path))
        {
            data = null;
            Debug.Log("No save file found");
            return false;
        }

        string json = File.ReadAllText(path);
        data = JsonUtility.FromJson<SaveData>(json);

        if (data == null)
        {
            Debug.LogWarning("Failed to parse save file");
            return false;
        }

        Debug.Log("Save loaded");
        return true;
    }
}
