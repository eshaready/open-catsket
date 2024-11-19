using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IsAButton : MonoBehaviour
{
    private bool isPressed = false;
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
            sr.sprite = buttonDown;
        } else
        {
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
                    EventBus.Publish<ButtonEnterEvent>(new ButtonEnterEvent());
                }
                isPressed = true;
            }
        }
    }

    public bool ButtonState()
    {
        return isPressed;
    }
}
