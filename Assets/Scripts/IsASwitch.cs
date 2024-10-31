using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IsASwitch : MonoBehaviour
{
    private bool isFlipped = false;

    public void FlipSwitch()
    {
        isFlipped = !isFlipped;

        // TODO: Update to whatever we actually want switch to do when flipped\
        transform.Rotate(0, 0, 180);
    }

    public void FlipSwitch(bool state)
    {
        isFlipped = state;

        // TODO: Update to whatever we actually want switch to do when flipped\
    }

    public bool SwitchState()
    {
        return isFlipped;
    }
}
