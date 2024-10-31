using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class UsesButtonOrSwitch : MonoBehaviour
{
    [SerializeField] private bool usesButton = false;
    [SerializeField] private bool usesSwitch = false;
    [SerializeField] private bool startState = false;

    private IsAButton myButton;
    private IsASwitch mySwitch;

    private bool myState = false;
    void Start()
    {
        // Error check for missing needed button child
        if (usesButton)
        {
            usesButton = false;
            foreach (Transform child in transform)
            {
                if (child.GetComponent<IsAButton>() != null)
                {
                    usesButton = true;
                    myButton = child.gameObject.GetComponent<IsAButton>();
                    break;
                }
            }

            if (!usesButton)
            {
                Debug.LogError("This object is marked to use a Button, but no child with an IsAButton component was found.");
            }


        }

        // Error check for missing needed switch child
        if (usesSwitch)
        {
            usesSwitch = false;
            foreach (Transform child in transform)
            {
                if (child.GetComponent<IsASwitch>() != null)
                {
                    usesSwitch = true;
                    mySwitch = child.gameObject.GetComponent<IsASwitch>();
                    mySwitch.FlipSwitch(startState);
                    break;
                }
            }

            if (!usesSwitch)
            {
                Debug.LogError("This object is marked to use a Switch, but no child with an IsASwitch component was found.");
            }
        }

        // State init
        OnButtonOrSwitchUsed(startState);
    }

    void Update()
    {
        if (usesButton)
        {
            if (startState == false)
            {
                if (myButton.ButtonState() != myState)
                {
                    myState = myButton.ButtonState();
                    OnButtonOrSwitchUsed(myState);
                }
            }
            else
            {
                if (myButton.ButtonState() == myState)
                {
                    myState = !myButton.ButtonState();
                    OnButtonOrSwitchUsed(myState);
                }
            }
        }
        if (usesSwitch)
        {
            if (mySwitch.SwitchState() != myState)
            {
                myState = mySwitch.SwitchState();
                OnButtonOrSwitchUsed(myState);
            }
        }
    }

    protected abstract void OnButtonOrSwitchUsed(bool newState);
}
