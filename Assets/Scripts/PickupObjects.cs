using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupObjects : MonoBehaviour
{
    private GameObject toGrab;
    private bool canGrab;
    private bool grabbing;
    private bool shifting = false;

    private void Start()
    {
        EventBus.Subscribe<BeginBoxJumpEvent>(BoxEntered);
    }

    void BoxEntered(BeginBoxJumpEvent e)
    {
        shifting = true;
        Drop();
    }

    private void Grab()
    {
        grabbing = true;
        canGrab = false;
        if (toGrab != null)
        {
            if (toGrab.GetComponent<Rigidbody>() != null)
            {
                toGrab.GetComponent<Rigidbody>().useGravity = false;
                toGrab.GetComponent<Rigidbody>().mass = 1f;
            }
        }
    }

    private void Drop()
    {
        grabbing = false;
        canGrab = false;
        if (toGrab != null)
        {
            if (toGrab.GetComponent<Rigidbody>() != null)
            {
                toGrab.GetComponent<Rigidbody>().mass = toGrab.GetComponent<Grabbable>().originalMass / 2;
                if (!shifting)
                {
                    HasCharacterSprites facing = GetComponentInChildren<HasCharacterSprites>();
                    Vector3 horizontal = transform.right * 35;
                    if (!facing.FacingRight()){
                        horizontal = transform.right * -35;
                    }
                    toGrab.GetComponent<Rigidbody>().AddForce(horizontal + (transform.up * 25), ForceMode.Impulse);
                }
                toGrab.GetComponent<Rigidbody>().mass = toGrab.GetComponent<Grabbable>().originalMass / 2;
                toGrab.GetComponent<Rigidbody>().useGravity = true;
            }
            toGrab = null;
        }
        shifting = false;
    }

    private void Update()
    {
        if (grabbing)
        {
            toGrab.transform.position = transform.position + transform.up;
            if (Input.GetKeyDown(KeyCode.Z))
            {
                Drop();
            }
        }
        if (!grabbing && canGrab && Input.GetKey(KeyCode.Z))
        {
            Grab();
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.GetComponent<Grabbable>() != null && !grabbing)
        {
            canGrab = true;
            toGrab = other.gameObject;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!grabbing && other.gameObject.GetComponent<Grabbable>() != null)
        {
            canGrab = false;
        }
    }

    private void OnCollisionStay(Collision other)
    {
        if (other.gameObject.GetComponent<Grabbable>() != null && !grabbing)
        {
            canGrab = true;
            toGrab = other.gameObject;
        }
    }

    private void OnCollisionExit(Collision other)
    {
        if (!grabbing && other.gameObject.GetComponent<Grabbable>() != null)
        {
            canGrab = false;
        }
    }
}
