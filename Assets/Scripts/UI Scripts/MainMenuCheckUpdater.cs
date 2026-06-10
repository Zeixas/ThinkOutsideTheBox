using UnityEngine;
using UnityEngine.UI;

public class MainMenuCheckUpdater : MonoBehaviour
{
    [System.Serializable]
    public class LevelUIElements
    {
        public int levelNumber;
        
        [Header("UI Objects to Toggle")]
        public Button levelButton;
        public GameObject lockIcon;
        public GameObject textDimmer;
        public GameObject checkmark;
    }

    [Header("Configure Level Elements")]
    [SerializeField] private LevelUIElements level1;
    [SerializeField] private LevelUIElements level2;
    [SerializeField] private LevelUIElements level3;
    [SerializeField] private LevelUIElements level4;

    void Start()
    {
        UpdateLevelSelectMenu();
    }

    public void UpdateLevelSelectMenu()
    {
        int highestUnlocked = ProgressManager.GetHighestUnlockedLevel();
        Debug.Log($"PROGRESS SYSTEM: Highest unlocked level index is: {highestUnlocked}");

        ProcessLevelState(level1, highestUnlocked >= 1, highestUnlocked > 1);

        ProcessLevelState(level2, highestUnlocked >= 2, highestUnlocked > 2);

        ProcessLevelState(level3, highestUnlocked >= 3, highestUnlocked > 3);

        ProcessLevelState(level4, highestUnlocked >= 4, highestUnlocked > 4); 
    }

    private void ProcessLevelState(LevelUIElements level, bool isUnlocked, bool isCompleted)
    {
        if (level == null) return;

        if (level.levelButton != null) level.levelButton.interactable = isUnlocked;
        if (level.lockIcon != null) level.lockIcon.SetActive(!isUnlocked);
        if (level.textDimmer != null) level.textDimmer.SetActive(!isUnlocked);

        if (level.checkmark != null)
        {
            level.checkmark.SetActive(isCompleted);
        }
    }

    [ContextMenu("DEBUG: Complete All Levels")]
    public void DebugCompleteAll()
    {
        ProgressManager.UnlockNextLevel(5); 
        UpdateLevelSelectMenu();
    }

    [ContextMenu("DEBUG: Wipe All Progress Data")]
    public void ResetAllProgress()
    {
        ProgressManager.ClearAllProgress();
        UpdateLevelSelectMenu();
        Debug.Log("Progress Manager data cleared from registry.");
    }
}