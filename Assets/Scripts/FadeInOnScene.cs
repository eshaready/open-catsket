using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeInOnScene : MonoBehaviour
{
    // Start is called before the first frame update

    FadeScript fade;

    private void Awake()
    {
        fade = GetComponent<FadeScript>();
        fade.FadeOut();
        Debug.Log("Fading finished, now we should publish the event.");
    }
    void Start()
    {
        EventBus.Subscribe<DieAndResetEvent>(_FadeOnDeath);
        EventBus.Subscribe<SceneResetEvent>(_FadeOnReset);
       
        
    }

    void _FadeOnDeath(DieAndResetEvent e)
    {
        fade.FadeOut();
        Debug.Log("Fading out");
    }

    void _FadeOnReset(SceneResetEvent e)
    {
        fade.FadeOut();

    }

    

    // Update is called once per frame
    void Update()
    {
        
    }
}
