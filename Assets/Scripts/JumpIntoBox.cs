using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpIntoBox : MonoBehaviour
{
    bool catNearBox;
    bool inBox;
    GameObject nearestBox;

    // Start is called before the first frame update
    void Start()
    {
        catNearBox = false;
        inBox = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (catNearBox && !inBox)
        {
            if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
            {
                // we want to actually get into the box
                // lerp the cat into the box
                // do changes to switch it into a dead cat
                // lerp the cat out of the box. upwards
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Box"))
        {
            catNearBox = true;
            nearestBox = other.gameObject;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Box"))
        {
            catNearBox = false;
            nearestBox = null;
        }
    }
}
