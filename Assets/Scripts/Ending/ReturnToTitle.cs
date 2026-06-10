using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToTitle : MonoBehaviour
{
    public void LoadTitleScene()
    {
        SceneManager.LoadScene("Main Menu"); 
    }
}