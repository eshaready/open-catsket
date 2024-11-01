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
        if (other.transform.CompareTag("Collectible"))
        {
            // collect it
            keyCollected = true;
            Destroy(other.gameObject);
        }
    }
}
