using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeInOnScene : MonoBehaviour
{
    // Start is called before the first frame update

    FadeScript fade;
    void Start()
    {
        fade = GetComponent<FadeScript>();
        fade.FadeOut();
        EventBus.Publish<DoneFadingEvent>(new DoneFadingEvent());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
