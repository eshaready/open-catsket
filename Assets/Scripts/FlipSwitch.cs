using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlipSwitch : MonoBehaviour
{
    public bool catNearSwitch;
    private GameObject closestSwitch;

    void Start()
    {
        catNearSwitch = false;
        closestSwitch = null;
    }

    void Update()
    {
        if (catNearSwitch)
        {
            if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
            {
                closestSwitch.GetComponent<IsASwitch>().FlipSwitch();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Switch"))
        {
            catNearSwitch = true;
            closestSwitch = other.gameObject;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Switch"))
        {
            catNearSwitch = false;
            closestSwitch = null;
        }
    }
}
