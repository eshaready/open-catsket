using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuEnterGame : MonoBehaviour
{
    public string nextSceneName = "Level1";
    public float waitBeforeLoading = 1.0f;
    public FadeScript fade;
    // Start is called before the first frame update
    void Start()
    {
        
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
        //fade.fadein = true;
        yield return new WaitForSeconds(waitBeforeLoading);
        SceneManager.LoadScene(nextSceneName);
    }
}
