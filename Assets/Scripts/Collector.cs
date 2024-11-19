using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collector : MonoBehaviour
{
    public bool keyCollected;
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
            other.transform.position = new Vector3(transform.position.x, transform.position.y + 0.5f, transform.position.z);
            other.GetComponent<BoxCollider>().enabled = false;
            other.transform.parent = transform;
        }
    }
}
