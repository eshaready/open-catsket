using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collector : MonoBehaviour
{
    public bool keyCollected;
    public float keyCollectionXDisplacement = -0.6f;
    public float keyCollectionYDisplacement = 0f;
    public float keyRotation = -90;
    // Start is called before the first frame update
    void Start()
    {
        keyCollected = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Key"))
        {
            // collect it

            EventBus.Publish<KeyEvent>(new KeyEvent());
            keyCollected = true;
            other.transform.position = new Vector3(transform.position.x + keyCollectionXDisplacement, transform.position.y + keyCollectionYDisplacement, transform.position.z);
            other.transform.eulerAngles = new Vector3(0, 0, keyRotation);
            other.GetComponent<BoxCollider>().enabled = false;
            other.transform.parent = transform;
        }
    }
}
