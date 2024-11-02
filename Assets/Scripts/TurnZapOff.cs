using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnZapOff : UsesButtonOrSwitch
{
    protected override void OnButtonOrSwitchUsed(bool newState)
    {
        foreach (Transform child in transform)
        {
            if (child.tag == "Enemy")
            {
                child.gameObject.SetActive(!newState);
            }
        }
    }
}