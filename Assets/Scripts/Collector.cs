using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collector : MonoBehaviour
{
    public bool keyCollected;
    float keyCollectionXDisplacement = 0f;
    float keyCollectionYDisplacement = 0.6f;
    float keyRotation = 0;
    Transform key;

    // Start is called before the first frame update
    void Start()
    {
        keyCollected = false;
        EventBus.Subscribe<UnlockDoorEvent>(OnDoorUnlockEvent);
    }

    // Update is called once per frame
    void Update()
    {
        if (GetComponent<PickupObjects>().grabbing && keyCollected && key != null)
        {
            key.position = new Vector3(transform.position.x + keyCollectionXDisplacement, transform.position.y + keyCollectionYDisplacement + 1.2f, transform.position.z);
        } else if (!GetComponent<PickupObjects>().grabbing && keyCollected && key != null)
        {
            key.position = new Vector3(transform.position.x + keyCollectionXDisplacement, transform.position.y + keyCollectionYDisplacement, transform.position.z);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Key"))
        {
            // collect it

            EventBus.Publish<KeyEvent>(new KeyEvent());
            keyCollected = true;
            key = other.transform;
            key.position = new Vector3(transform.position.x + keyCollectionXDisplacement, transform.position.y + keyCollectionYDisplacement, transform.position.z);
            key.eulerAngles = new Vector3(0, 0, keyRotation);
            key.GetComponent<BoxCollider>().enabled = false;
            key.parent = transform;
        }
    }

    void OnDoorUnlockEvent(UnlockDoorEvent e)
    {
        if (keyCollected)
        {
            Destroy(key.gameObject);
            key = null;
        }
    }
}
