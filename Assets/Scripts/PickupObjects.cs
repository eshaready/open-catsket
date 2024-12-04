using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupObjects : MonoBehaviour
{
    private GameObject toGrab;
    private bool canGrab;
    public bool grabbing;
    private bool alive = true;

    private void Start()
    {
        EventBus.Subscribe<AliveEvent>(FlipAlive);
        EventBus.Subscribe<BeginBoxJumpEvent>(Shift);
    }

    void FlipAlive(AliveEvent e)
    {
        alive = true;
    }

    void Shift(BeginBoxJumpEvent e)
    {
        alive = false;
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
                EventBus.Publish<BoxGrabEvent>(new BoxGrabEvent());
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
                if (alive)
                {
                    EventBus.Publish<BoxThrowEvent>(new BoxThrowEvent());
                    HasCharacterSprites facing = GetComponentInChildren<HasCharacterSprites>();
                    float horizontal = 55;
                    float vertical = 40;
                    if (!facing.FacingRight())
                    {
                        horizontal = -55;
                    }
                    toGrab.GetComponent<Rigidbody>().AddForce(new Vector3(horizontal, vertical, 0), ForceMode.Impulse);
                    Debug.Log(horizontal);
                }
                toGrab.GetComponent<Rigidbody>().mass = toGrab.GetComponent<Grabbable>().originalMass;
                toGrab.GetComponent<Rigidbody>().useGravity = true;
            }
        }
    }

    private void Update()
    {
        if (FollowPlayer.dontMove)
        {
            return;
        }
        if (grabbing && toGrab != null)
        {
            toGrab.transform.position = transform.position + transform.up;
            if (Input.GetKeyDown(KeyCode.Z))
            {
                Drop();
            }
        } else if (toGrab == null)
        {
            grabbing = false;
        }

        if (!grabbing && canGrab && Input.GetKeyDown(KeyCode.Z))
        {
            Grab();
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (alive)
        {
            AttemptGrabSet(other.gameObject);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        AttemptGrabCancel(other.gameObject);
    }

    private void OnCollisionStay(Collision other)
    {
        if (alive)
        {
            AttemptGrabSet(other.gameObject);
        }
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
