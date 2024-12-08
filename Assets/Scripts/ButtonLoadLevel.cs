using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonLoadLevel : MonoBehaviour
{
    Button button;
    public FadeScript fade;
    public string scene;
    // Start is called before the first frame update
    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(TaskOnClick);
        //EventBus.Subscribe<FadedToBlackEvent>(_HasFaded);
    }

    void TaskOnClick()
    {
        EventBus.Publish<ClickEvent>(new ClickEvent());
        fade.FadeIn();
        StartCoroutine(WaitFade());
    }

    IEnumerator WaitFade()
    {
        yield return new WaitForSeconds(1.1f);
        SceneManager.LoadScene(scene);


    }

}
