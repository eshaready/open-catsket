using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grabbable : MonoBehaviour
{
    public float originalMass;
    // Start is called before the first frame update
    void Start()
    {
        if (GetComponent<Rigidbody>() != null)
        {
            originalMass = GetComponent<Rigidbody>().mass;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
