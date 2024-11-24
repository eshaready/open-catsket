using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IsAButton : MonoBehaviour
{
    private bool isPressed = false;
    private int endState = 3;
    public Sprite buttonUp;
    public Sprite buttonDown;

    SpriteRenderer sr;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {

        if (isPressed)
        {
            if (endState == 5)
            {
                EventBus.Publish<LaserOnEvent>(new LaserOnEvent());
                EventBus.Publish<ButtonEnterEvent>(new ButtonEnterEvent());
                endState = 6;
            }
            if (endState == 4)
            {
                endState = 5;
            }
            sr.sprite = buttonDown;
        }
        else
        {
            if (endState == 1)
            {
                EventBus.Publish<LaserOffEvent>(new LaserOffEvent());
                endState = 2;
            }
            if (endState == 0)
            {
                endState = 1;
            }
            sr.sprite = buttonUp;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.GetComponent<PressesButton>() != null)
        {
            if (other.gameObject.GetComponent<PressesButton>().enabled)
            {
                isPressed = false;
                if (endState > 2)
                {
                    endState = 0;
                }
            }
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.gameObject.GetComponent<PressesButton>() != null)
        {
            if (other.gameObject.GetComponent<PressesButton>().enabled)
            {
                if (!isPressed)
                {

                }
                isPressed = true;
                if (endState < 4)
                {
                    endState = 4;
                }
            }
        }
    }

    public bool ButtonState()
    {
        return isPressed;
    }
}
