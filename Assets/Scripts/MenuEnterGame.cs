using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(100)]
public class MenuEnterGame : MonoBehaviour
{
    public string nextSceneName = "Cutscene";
    public float waitBeforeLoading = 0f;
    public FadeScript fade;
    // Start is called before the first frame update
    void Start()
    {
        EventBus.Subscribe<FadedToBlackEvent>(_LoadCutscene);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
        {
            Debug.Log("Entering game!");
            StartCoroutine(LoadLevelSelect());
        }
    }

    IEnumerator LoadLevelSelect()
    {
        
        yield return new WaitForSeconds(waitBeforeLoading);
        fade.fadein = true;

        StartCoroutine(Music());
    }

    IEnumerator Music()
    {

        float elapsedTime = 0f;
        while (elapsedTime < 1f)
        {
            if (SceneManager.GetActiveScene().name == "Level10" || SceneManager.GetActiveScene().name == "LevelSelect" || SceneManager.GetActiveScene().name == "MainMenu")
            {
                MusicManager.fadeVol = 1f - (elapsedTime / 1f);
            }
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        MusicManager.fadeVol = 0f;
    }

    void _LoadCutscene(FadedToBlackEvent e)
    {
        Debug.Log(nextSceneName);
        SceneManager.LoadScene("Cutscene");
    }
}
