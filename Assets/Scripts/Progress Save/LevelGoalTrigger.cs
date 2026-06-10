using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelGoalTrigger : MonoBehaviour
{
    [Header("Scene Routing Setup")]
    [SerializeField] private string endingCutsceneName = "Ending Cutscene";
    
    [SerializeField] private string finalLevelName = "Level 4";

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            HandleWinTransition();
        }
    }

    private void HandleWinTransition()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;

        if (currentSceneName == finalLevelName)
        {
            ProgressManager.UnlockNextLevel(5); 
            
            Debug.Log("Level 4 Clear! Transitioning to Ending Cutscene.");
            SceneManager.LoadScene(endingCutsceneName);
        }
        else
        {
            int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

            if (currentSceneName.StartsWith("Level "))
            {
                string levelNumString = currentSceneName.Replace("Level ", "").Trim();
                if (int.TryParse(levelNumString, out int currentLevelNum))
                {
                    ProgressManager.UnlockNextLevel(currentLevelNum + 1);
                }
            }

            if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextSceneIndex);
            }
            else
            {
                Debug.LogWarning("Next scene missing from Build Settings! Defaulting to Main Menu.");
                SceneManager.LoadScene("Main Menu");
            }
        }
    }
}