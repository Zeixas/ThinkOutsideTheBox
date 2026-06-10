using UnityEngine;
using UnityEngine.UI; 

public class LevelSelectMenu : MonoBehaviour
{
    [System.Serializable]
    public class LevelUIElements
    {
        public int levelNumber;
        public Button levelButton;       
        public GameObject lockIconGo;    
        public GameObject darkMaskGo;    
    }

    [Header("Configure Your Levels")]
    public LevelUIElements[] levels;

    void OnEnable()
    {
        UpdateLevelButtons();
    }

    void Start()
    {
        UpdateLevelButtons();
    }

    private void UpdateLevelButtons()
    {
        int highestUnlocked = ProgressManager.GetHighestUnlockedLevel();

        foreach (var lvl in levels)
        {
            if (lvl.levelButton == null) continue;

            bool isUnlocked = (lvl.levelNumber == 1) || (highestUnlocked >= lvl.levelNumber);

            lvl.levelButton.interactable = isUnlocked;

            if (lvl.lockIconGo != null)
            {
                lvl.lockIconGo.SetActive(!isUnlocked); 
            }

            if (lvl.darkMaskGo != null)
            {
                lvl.darkMaskGo.SetActive(!isUnlocked);
            }
        }
    }
}