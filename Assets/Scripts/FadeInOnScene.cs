using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeInOnScene : MonoBehaviour
{
    // Start is called before the first frame update

    FadeScript fade;
    void Start()
    {
        EventBus.Subscribe<DieAndResetEvent>(_FadeOnDeath);
        fade = GetComponent<FadeScript>();
        fade.FadeOut();
        Debug.Log("Fading finished, now we should publish the event.");
        
    }

    void _FadeOnDeath(DieAndResetEvent e)
    {
        fade.FadeOut();
    }

    

    // Update is called once per frame
    void Update()
    {
        
    }
}
