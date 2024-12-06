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

    // Track objects pressing the button
    private List<GameObject> pressingObjects = new List<GameObject>();

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        // Remove invalid objects from pressingObjects list
        pressingObjects.RemoveAll(obj => obj == null || !obj.GetComponent<Collider>().enabled);

        // Update button state based on pressingObjects list
        isPressed = pressingObjects.Count > 0;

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

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<PressesButton>() != null &&
            other.gameObject.GetComponent<PressesButton>().enabled)
        {
            if (!pressingObjects.Contains(other.gameObject))
            {
                pressingObjects.Add(other.gameObject);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (pressingObjects.Contains(other.gameObject))
        {
            pressingObjects.Remove(other.gameObject);
        }
    }

    public bool ButtonState()
    {
        return isPressed;
    }
}