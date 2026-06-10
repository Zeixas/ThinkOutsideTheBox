using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseMenuManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject pauseMenuPanel;
    public GameObject deathMenuPanel; 

    private bool isPaused = false;
    private bool isDead = false; 

    void Update()
    {
        if (isDead) return;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused) 
            {
                Resume();
            }
            else 
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    public void Pause()
    {
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void TriggerDeath()
    {
        isDead = true; 
        Time.timeScale = 0f; 

        if (deathMenuPanel != null)
        {
            deathMenuPanel.SetActive(true);
            Debug.Log("Death screen successfully shown in Level 2!");
        }
        else
        {
            Debug.LogWarning("Death Menu Panel missing! Using standard Pause Panel as backup.");
            if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
        }
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main Menu");
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}