using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioCheck : MonoBehaviour
{
    void Start()
    {
        SoundManager.Initialize();
        MusicManager.Initialize();
    }
}
