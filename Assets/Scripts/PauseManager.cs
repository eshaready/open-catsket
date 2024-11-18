using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseMenu;
    public static bool paused = false;
    public Image image;

    void Start()
    {
        setPause(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && SceneManager.GetActiveScene().name != "MainMenu" && SceneManager.GetActiveScene().name != "LevelSelect")
        {
            setPause(!paused);
        }
    }

    public void setPause(bool paused)
    {
        PauseManager.paused = paused;
        pauseMenu.SetActive(paused);
        if (image != null)
        {
            image.enabled = paused;
        }
        Time.timeScale = paused ? 0f : 1f;
    }
}
