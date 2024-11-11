using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CheatToggle : MonoBehaviour
{

    public string[] levels;
    private int currentLevelIndex = 0;
    // Start is called before the first frame update

    private void Awake()
    {
        DontDestroyOnLoad(this);
        if(FindObjectsOfType<CheatToggle>().Length > 1)
        {
            Destroy(gameObject);
            return;
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Check for key press to cycle the levels
        if (Input.GetKeyDown(KeyCode.LeftBracket))
        {
            LoadPrev();
        }
        else if (Input.GetKeyDown(KeyCode.RightBracket))
        {
            LoadNext();
        } else if (Input.GetKeyDown(KeyCode.R))
        {
            ReloadCurrent();
        }
    }

    void LoadPrev()
    {
        currentLevelIndex--;
        if (currentLevelIndex < 0)
        {
            currentLevelIndex = levels.Length - 1;
        }
        SceneManager.LoadScene(levels[currentLevelIndex]);
    }

    void LoadNext()
    {
        currentLevelIndex++;
        if (currentLevelIndex >= levels.Length)
        {
            currentLevelIndex = 0;
        }
        SceneManager.LoadScene(levels[currentLevelIndex]);
    }

    void ReloadCurrent()
    {
        SceneManager.LoadScene(levels[currentLevelIndex]);
    }
}
