using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CheatToggle : MonoBehaviour
{

    private int NUMLEVELS = 7;
    private int currentLevelIndex;
    private Scene scene;
    // Start is called before the first frame update


    void Start()
    {
        scene = SceneManager.GetActiveScene();
        char sceneNamelastIndex = scene.name[scene.name.Length - 1];
        if (char.IsDigit(sceneNamelastIndex))
        {
            currentLevelIndex = (int)char.GetNumericValue(sceneNamelastIndex);
        }
        else 
        {
            currentLevelIndex = 1;   
        }
        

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
        }
        else if (Input.GetKeyDown(KeyCode.R))
        {
            ReloadCurrent();
        }
    }

    void LoadPrev()
    {
        currentLevelIndex--;
        if (currentLevelIndex < 1)
        {
            currentLevelIndex = NUMLEVELS;
        }
        SceneManager.LoadScene("level" + currentLevelIndex);
    }

    void LoadNext()
    {
        currentLevelIndex++;
        if (currentLevelIndex > NUMLEVELS)
        {
            currentLevelIndex = 1;
        }
        SceneManager.LoadScene("level" + currentLevelIndex);
    }

    void ReloadCurrent()
    {
        SceneManager.LoadScene("level" + currentLevelIndex);
    }
}
