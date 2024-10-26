using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialTextTrigger : MonoBehaviour
{
    bool triggered;
    public string tutorial_text;
    // Start is called before the first frame update
    void Start()
    {
        triggered = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!triggered && other.transform.CompareTag("Player"))
        {
            triggered = true;
            EventBus.Publish<TutorialTriggerEvent>(new TutorialTriggerEvent(tutorial_text));
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!triggered && collision.transform.CompareTag("Player"))
        {
            triggered = true;
            EventBus.Publish<TutorialTriggerEvent>(new TutorialTriggerEvent(tutorial_text));
        }
    }
}
