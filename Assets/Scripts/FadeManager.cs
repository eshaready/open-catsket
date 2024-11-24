using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static System.TimeZoneInfo;

public class FadeScript : MonoBehaviour
{
    // Start is called before the first frame update

    public CanvasGroup canvasgroup;
    public bool fadein = false;
    public bool fadeout = false;

    private float transitionTime = 1f;

    void Start()
    {
        EventBus.Subscribe<TrueDeadEvent>(_ResetAlpha);
    }

    void _ResetAlpha(TrueDeadEvent e)
    {
        FadeIn();
    }



    // Update is called once per frame
    void Update()
    {
        if (fadein)
        {
            if (canvasgroup.alpha < 1)
            {
                canvasgroup.alpha += transitionTime * Time.deltaTime;
                if (canvasgroup.alpha >= 1)
                {
                    fadein = false;
                }
            }
        }

        if (fadeout)
        {
            if (canvasgroup.alpha >= 0)
            {
                canvasgroup.alpha -= transitionTime * Time.deltaTime;
                if (canvasgroup.alpha == 0)
                {
                    fadeout = false;
                    EventBus.Publish<DoneFadingEvent>(new DoneFadingEvent());
                }
            }
        }
    }

    public void FadeIn()
    {
        fadein = true;
    }

    public void FadeOut()
    {
        FollowPlayer.dontMove = true;
        fadeout = true;
    }
}
