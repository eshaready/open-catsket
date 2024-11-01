using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightSwitchEXAMPLE : UsesButtonOrSwitch
{
    protected override void OnButtonOrSwitchUsed(bool newState)
    {
        if (newState)
        {
            GetComponent<SpriteRenderer>().color = Color.white;
        }
        else
        {
            GetComponent<SpriteRenderer>().color = Color.black;
        }
    }
}
