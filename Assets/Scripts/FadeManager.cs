using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static System.TimeZoneInfo;

public class FadeScript : MonoBehaviour
{
    // Start is called before the first frame update

    public CanvasGroup canvasgroup;
    public bool fadein = false;
    public bool fadeout = false;
    public bool checkVol = false;

    private float transitionTime = 1f;
    private float elapsedTime = 0f;

    void Start()
    {
        EventBus.Subscribe<DieAndResetEvent>(_ResetAlpha);
        canvasgroup.transform.parent.gameObject.SetActive(true);
        //canvasgroup.gameObject.SetActive(false);
    }

    void _ResetAlpha(DieAndResetEvent e)
    {
        
        FadeIn();
    }



    // Update is called once per frame
    void Update()
    {
        if (fadein)
        {
            //Debug.Log("Fadein is true, begin fading to black");
            //canvasgroup.transform.parent.gameObject.SetActive(true);
            if (canvasgroup.alpha < 1)
            {
                //Debug.Log("Alpha is " + canvasgroup.alpha);
                canvasgroup.alpha += transitionTime * Time.deltaTime;
                if (canvasgroup.alpha >= 1)
                {
                    fadein = false;
                    checkVol = false;
                    EventBus.Publish<FadedToBlackEvent>(new FadedToBlackEvent());
                    //canvasgroup.transform.parent.gameObject.SetActive(false);
                }
            }
        }

        if (fadeout)
        {
            //Debug.Log("Fadeout is true, begin fading out");
            //canvasgroup.transform.parent.gameObject.SetActive(true);
            if (canvasgroup.alpha >= 0)
            {
                checkVol = true;
                //Debug.Log("Alpha is " + canvasgroup.alpha);
                //Debug.Log("Deltatime is " + Time.deltaTime);
                //Debug.Log("TransitionTime is " + transitionTime);
                canvasgroup.alpha -= transitionTime * Time.deltaTime;
                elapsedTime += Time.deltaTime;
                if (canvasgroup.alpha <= 0)
                {
                    fadeout = false;
                    EventBus.Publish<DoneFadingEvent>(new DoneFadingEvent());
                    //canvasgroup.transform.parent.gameObject.SetActive(false);
                }
            }
        }

        if (checkVol)
        {
            if (!fadeout && !fadein)
            {
                MusicManager.fadeVol = 1f;
            }
            else
            {
                MusicManager.fadeVol = 1 - canvasgroup.alpha;
            }
        }
        
    }

    public void FadeIn()
    {
        //Debug.Log("Fading to black");
        fadein = true;
    }

    public void FadeOut()
    {
        if(SceneManager.GetActiveScene().name != "MainMenu")
        {
            Debug.Log("Movement disabled");
            FollowPlayer.dontMove = true;
        }
        else
        {
            FollowPlayer.dontMove = false;
        }
        
        fadeout = true;
    }
}
