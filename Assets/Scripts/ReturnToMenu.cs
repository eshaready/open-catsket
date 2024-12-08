using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToMenu : MonoBehaviour
{
    // Start is called before the first frame update
    private int numEsc = 0;
    public FadeScript fade;
    public string scene;
    public float waitDuration;
    bool noHitEscape = false;
    void Start()
    {
        EventBus.Subscribe<FadedToBlackEvent>(_HasFaded);
        StartCoroutine(PlayAndFade());
    }

    void _HasFaded(FadedToBlackEvent e)
    {
        SceneManager.LoadScene(scene);
    }

    IEnumerator PlayAndFade()
    {
        yield return new WaitForSeconds(waitDuration);
        noHitEscape = true;
        fade.FadeIn();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            numEsc++;
            if (numEsc == 2 && !noHitEscape)
            {
                fade.FadeIn();
            }
        }
    }
}
