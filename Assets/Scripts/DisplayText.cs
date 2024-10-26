using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DisplayText : MonoBehaviour
{
    TMP_Text text;
    Subscription<LevelCompleteEvent> levelComplete;
    Subscription<TutorialTriggerEvent> tutorial;

    // Start is called before the first frame update
    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        text.text = "";
        levelComplete = EventBus.Subscribe<LevelCompleteEvent>(levelCompleteShowText);
        tutorial = EventBus.Subscribe<TutorialTriggerEvent>(tutorialShowText);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void levelCompleteShowText(LevelCompleteEvent e)
    {
        text.text = "Reached the end of this room... \nPress space to continue escaping!";
        StartCoroutine(FadeOutText());
    }

    void tutorialShowText(TutorialTriggerEvent e)
    {
        text.text = e.tutorial_text;
        StartCoroutine(FadeOutText());
    }

    IEnumerator FadeOutText()
    {
        yield return new WaitForSeconds(2f);
        text.text = "";
    }
}
