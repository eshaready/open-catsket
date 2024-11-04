using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpIntoBox : MonoBehaviour
{
    bool catNearBox;
    bool inBox;
    GameObject nearestBox;
    GameObject parentBox;
    float jumpDuration = 0.2f;
    bool isJumping;
    Rigidbody rb;
    Rigidbody boxRb;
    BoxCollider boxColl;
    HasSuperStates hss;
    SpriteRenderer sr;


    // Start is called before the first frame update
    void Start()
    {
        catNearBox = false;
        inBox = false;
        isJumping = false;
        rb = GetComponent<Rigidbody>();
        hss = GetComponent<HasSuperStates>();
        sr = transform.GetChild(0).GetComponent<SpriteRenderer>();
    }

    public Vector3 getCurrentBoxPos()
    {
        if (parentBox != null)
        {
            return parentBox.transform.position;
        } else
        {
            return nearestBox.transform.position;
        }
    }

    public TetherSettings getBoxTetherSettings()
    {
        if (parentBox == null)
        {
            Debug.Log("Parent box is null, returning nearest box tether settings");
            if (nearestBox.transform.parent.GetComponent<TetherSettings>())
            {
                return nearestBox.transform.parent.GetComponent<TetherSettings>();
            }
            else
            {
                return nearestBox.GetComponent<TetherSettings>();
            }
        } else
        {
            Debug.Log("Parent box isn't null, returning parent box tether settings");
            if (parentBox.transform.parent.GetComponent<TetherSettings>())
            {
                return parentBox.transform.parent.GetComponent<TetherSettings>();
            }
            else
            {
                return parentBox.GetComponent<TetherSettings>();
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (catNearBox && !inBox)
        {
            if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift) && !isJumping && !inBox)
            {
                if (hss.getSuperState() == HasSuperStates.SuperState.GHOST)
                {
                    parentBox = null;
                    Debug.Log("Set parent box to null");
                } else
                {
                    parentBox = nearestBox;
                }
                StartCoroutine(JumpingAnimation());
                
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
            //if (parentBox == null)
            //{
            //    parentBox = nearestBox;
            //}
            boxRb = nearestBox.GetComponentInParent<Rigidbody>();
            boxColl = nearestBox.transform.parent.GetComponent<BoxCollider>();
            //Debug.Log("Cat is touching box at pos " + getCurrentBoxPos());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Box"))
        {
            catNearBox = false;
           
            inBox = false; // for testing rn
            //Debug.Log("Cat is no longer touching box");
        }
    }


    IEnumerator JumpingAnimation()
    {
        
        isJumping = true;
        inBox = true;
        EventBus.Publish<BeginBoxJumpEvent>(new BeginBoxJumpEvent());
        Vector2 priorPosition = transform.position;
        Vector2 priorPeakPosition = priorPosition;
        priorPeakPosition.y += 1;

        // needs two vectors so we can jump up and then in
        Vector2 boxPosition = nearestBox.transform.position;
        Vector2 boxPeakPosition = boxPosition;
        boxPeakPosition.y += 1;

        Vector2 startPosition = transform.position;
        float elapsedTime = 0.0f;

        boxRb.isKinematic = true;
        boxColl.enabled = false;

        

        // first we jump UP above the box
        while (elapsedTime < jumpDuration)
        {
            transform.position = Vector2.Lerp(startPosition, boxPeakPosition, (elapsedTime/jumpDuration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        //transform.position = boxPeakPosition; // i've had issues and problems if i don't assure position is good
        elapsedTime = 0.0f; // reset so we can lerp again
        EventBus.Publish<EnterBoxEvent>(new EnterBoxEvent());

        sr.sortingOrder = 0;
        while (elapsedTime < jumpDuration)
        {
            transform.position = Vector2.Lerp(boxPeakPosition, boxPosition, (elapsedTime / jumpDuration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        //transform.position = boxPosition;



        // change to dead
        hss.toggleState();
        yield return new WaitForSeconds(0.4f);

        if (Mathf.Abs(priorPosition.x - boxPosition.x) < 0.5f && boxPosition.y - priorPosition.y < 0.5f)
        {
            priorPosition.y += 1.5f;
        } else if (priorPosition.y < boxPosition.y - 0.5f)
        {
            priorPosition.y += 2.0f;
        }

        elapsedTime = 0.0f;
        while (elapsedTime < jumpDuration)
        {
            transform.position = Vector2.Lerp(boxPosition, priorPeakPosition, (elapsedTime / jumpDuration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        elapsedTime = 0.0f;
        while (elapsedTime < jumpDuration)
        {
            transform.position = Vector2.Lerp(priorPeakPosition, priorPosition, (elapsedTime / jumpDuration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // aaand we're back!

        sr.sortingOrder = 20;
        isJumping = false;
        inBox = false;
        boxRb.isKinematic = false;
        boxColl.enabled = true;

    }
}
