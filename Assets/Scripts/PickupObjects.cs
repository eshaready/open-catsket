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
                toGrab.GetComponent<Rigidbody>().velocity = Vector3.zero;
                toGrab.GetComponent<Rigidbody>().mass = toGrab.GetComponent<Grabbable>().originalMass;
                if (!shifting)
                {
                    HasCharacterSprites facing = GetComponentInChildren<HasCharacterSprites>();
                    float horizontal = 55;
                    float vertical = 40;
                    if (!facing.FacingRight()){
                        horizontal = -55;
                    }
                    toGrab.GetComponent<Rigidbody>().AddForce(new Vector3(horizontal, vertical, 0), ForceMode.Impulse);
                    Debug.Log(horizontal);
                }
                toGrab.GetComponent<Rigidbody>().mass = toGrab.GetComponent<Grabbable>().originalMass;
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
        if (!grabbing && canGrab && Input.GetKeyDown(KeyCode.Z))
        {
            Grab();
        }
    }

    private void OnTriggerStay(Collider other)
    {
        AttemptGrabSet(other.gameObject);
    }

    private void OnTriggerExit(Collider other)
    {
        AttemptGrabCancel(other.gameObject);
    }

    private void OnCollisionStay(Collision other)
    {
        AttemptGrabSet(other.gameObject);
    }

    private void OnCollisionExit(Collision other)
    {
        AttemptGrabCancel(other.gameObject);
    }

    void AttemptGrabSet(GameObject grab)
    {
        if (grab.transform.parent != null)
        {
            AttemptGrabSet(grab.gameObject.transform.parent.gameObject);
        }
        if (grab.gameObject.GetComponent<Grabbable>() != null && !grabbing)
        {
            canGrab = true;
            toGrab = grab.gameObject;
        }
    }

    void AttemptGrabCancel(GameObject grab)
    {
        if (grab.transform.parent != null)
        {
            AttemptGrabCancel(grab.gameObject.transform.parent.gameObject);
        }
        if (grab.gameObject.GetComponent<Grabbable>() != null && !grabbing)
        {
            canGrab = false;
        }
    }
}
