using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelCompleteEvent
{
    public string current_level;
    public string next_level;

    public LevelCompleteEvent(string _curr_level, string _next_level)
    {
        current_level = _curr_level;
        next_level = _next_level;
        FollowPlayer.useDoorTransition = true;
    }
}

public class JumpEvent
{

    public JumpEvent()
    {
        Debug.Log("JumpEvent published.");
    }

}
public class GroundedEvent
{


}
public class RunEvent { }
public class EnterBoxEvent { }
public class BeginBoxJumpEvent { }
public class UnlockDoorEvent { }
public class OpenDoorEvent { }
public class DoorOpenToTextEvent { }
public class AliveEvent { }

public class DeadEvent { }
public class TrueDeadEvent { }
public class TextEventYou { }
public class TextEventThem { }

public class DieAndResetEvent { 


    public DieAndResetEvent()
    {
        Debug.Log("DieAndResetEvent occurred.");
    }
} // published only when our alive cat dies for real
public class KeyEvent { }
public class ButtonEnterEvent { }
public class FreeCamMoveEvent { }
public class FreeCamEvent { }
public class LaserOffEvent { }
public class LaserOnEvent { }
public class ClickEvent { }
public class BoxThrowEvent { }
public class BoxDestroyEvent { }
public class BoxGrabEvent { }

public class DoneFadingEvent
{ // published when our alpha goes from 1-->0 

    public DoneFadingEvent()
    {
        Debug.Log("DoneFadingEvent has occurred.");
    }

}

public class FadedToBlackEvent {

    public FadedToBlackEvent() {

        Debug.Log("FadedToBlackEvent has occurred.");
        }

} // published when our alpha goes from 0-->1


public class SceneResetEvent
{

    public SceneResetEvent()
    {
        Debug.Log("SceneResetEvent has occurred.");
    }

}

public class TutorialTriggerEvent
{
    public string tutorial_text;

    public TutorialTriggerEvent(string _text)
    {
        tutorial_text = _text;
    }
}