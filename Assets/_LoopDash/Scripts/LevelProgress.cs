using UnityEngine;

public static class LevelProgress
{
    private const string Prefix = "LevelCompleted_";

    public static bool IsCompleted(string sceneName)
        => PlayerPrefs.GetInt(Prefix + sceneName, 0) == 1;

    public static void MarkCompleted(string sceneName)
    {
        PlayerPrefs.SetInt(Prefix + sceneName, 1);
        PlayerPrefs.Save();
    }

    public static void Reset(string sceneName)
    {
        PlayerPrefs.DeleteKey(Prefix + sceneName);
    }
}