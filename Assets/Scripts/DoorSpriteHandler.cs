using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorSpriteHandler : MonoBehaviour
{
    public Sprite unlockedDoorSprite;
    public Sprite lockedDoorSprite;
    public Sprite[] openingDoorSprites;

    SpriteRenderer sr;

    Subscription<OpenDoorEvent> doorOpened;
    Subscription<UnlockDoorEvent> doorUnlocked;
    Subscription<DoorOpenToTextEvent> openToShowText;

    // Start is called before the first frame update
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        bool lockedDoor = transform.GetComponentInParent<GoalReached>().lockedDoor;
        if (lockedDoor)
        {
            sr.sprite = lockedDoorSprite;
        } else
        {
            sr.sprite = unlockedDoorSprite;
        }

        doorOpened = EventBus.Subscribe<OpenDoorEvent>(onOpenDoorEvent);
        doorUnlocked = EventBus.Subscribe<UnlockDoorEvent>(onUnlockDoorEvent);
        openToShowText = EventBus.Subscribe<DoorOpenToTextEvent>(onDoorOpenToTextEvent);
    }

    void onOpenDoorEvent(OpenDoorEvent e)
    {

    }

    IEnumerator AnimateDoorOpening()
    {
        for (int i = 0; i < openingDoorSprites.Length; i++)
        {
            sr.sprite = openingDoorSprites[i];
            yield return new WaitForSeconds(0.1f);
        }
    }

    void onUnlockDoorEvent(UnlockDoorEvent e)
    {
        sr.sprite = unlockedDoorSprite;
    }

    void onDoorOpenToTextEvent(DoorOpenToTextEvent e)
    {
        StartCoroutine(AnimateDoorOpening());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
