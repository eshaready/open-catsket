using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IsAButton : MonoBehaviour
{
    private bool isPressed = false;

    void OnTriggerStay(Collider other)
    {
        if (other.gameObject.GetComponent<PressesButton>() != null)
        {
            isPressed = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.GetComponent<PressesButton>() != null)
        {
            isPressed = false;
        }
    }

    public bool ButtonState()
    {
        return isPressed;
    }
}
