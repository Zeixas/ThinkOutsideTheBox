using UnityEngine;

public static class ProgressManager
{
    private const string LEVEL_KEY = "HighestUnlockedLevel";

    public static void UnlockNextLevel(int levelNumber)
    {
        int currentHighest = GetHighestUnlockedLevel();
        
        if (levelNumber > currentHighest)
        {
            PlayerPrefs.SetInt(LEVEL_KEY, levelNumber);
            PlayerPrefs.Save();
            Debug.Log($"Progress Saved! Unlocked Level: {levelNumber}");
        }
    }

    public static int GetHighestUnlockedLevel()
    {
        return PlayerPrefs.GetInt(LEVEL_KEY, 1);
    }

    public static void ClearAllProgress()
    {
        PlayerPrefs.DeleteKey(LEVEL_KEY);
        PlayerPrefs.Save();
        Debug.Log("All game progression wiped!");
    }
}