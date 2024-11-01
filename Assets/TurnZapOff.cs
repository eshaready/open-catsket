using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnZapOff : UsesButtonOrSwitch
{
    protected override void OnButtonOrSwitchUsed(bool newState)
    {
        if (newState)
        {
            gameObject.SetActive(false);
        }
        else
        {
            gameObject.SetActive(true);
        }
    }
}
