using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToMenu : MonoBehaviour
{
    // Start is called before the first frame update
    private int numEsc = 0;
    public FadeScript fade;
    void Start()
    {
        EventBus.Subscribe<FadedToBlackEvent>(_HasFaded);
    }

    void _HasFaded(FadedToBlackEvent e)
    {
        SceneManager.LoadScene("MainMenu");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            numEsc++;
            if (numEsc == 2)
            {
                fade.FadeIn();
            }
        }
    }
}
