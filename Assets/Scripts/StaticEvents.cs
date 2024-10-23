using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelCompleteEvent
{
    public int level;

    public LevelCompleteEvent(int _level)
    {
        level = _level;
    }
}

public class JumpEvent
{
    public bool currently_jumping;

    public JumpEvent(bool _currently_jumping)
    {
        currently_jumping = _currently_jumping;
    }
}
