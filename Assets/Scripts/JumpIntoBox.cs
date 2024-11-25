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
    public bool isJumping;
    Rigidbody rb;
    Rigidbody boxRb;
    BoxCollider boxColl;
    HasSuperStates hss;
    SpriteRenderer sr;
    CapsuleCollider catColl;
    Collider[] hitColliders;

    List<GameObject> nearbyBoxes;
    // nearbyBoxes logs all the boxes near to avoid the issue of 2+ being so close together that ontriggerenter/exit doesn't work properly
    // this leads to the player's parent or nearestbox not being accurate and shifting puts you in the wrong place

    int direction; // 1 is up 2 is left 3 is right 4 is up 2 units

    // Start is called before the first frame update
    void Start()
    {
        direction = 0;
        catNearBox = false;
        inBox = false;
        isJumping = false;
        nearestBox = null;
        parentBox = null;
        rb = GetComponent<Rigidbody>();
        hss = GetComponent<HasSuperStates>();
        sr = transform.GetChild(0).GetComponent<SpriteRenderer>();
        catColl = GetComponent<CapsuleCollider>();
        nearbyBoxes = new List<GameObject>();

        EventBus.Subscribe<TrueDeadEvent>(Damage);
    }


    void Damage(TrueDeadEvent e)
    {
        if (hss.getSuperState() == HasSuperStates.SuperState.GHOST && parentBox != null)
        {
            StartCoroutine(TravelToParent(direction));
        }
    }

    public Vector3 getCurrentBoxPos()
    {
        if (parentBox != null)
        {
            return parentBox.transform.position;
        } else
        {
            if (nearestBox != null)
            {
                return nearestBox.transform.position;
            } else
            {
                return Vector3.negativeInfinity;
            }
        }
    }

    public TetherSettings getBoxTetherSettings()
    {
        if (parentBox == null)
        {
            if (nearestBox != null)
            {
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
                return null;
            }
        } else
        {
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

    private void FixedUpdate()
    {
        RaycastHit up_unit1;
        RaycastHit left;
        RaycastHit right;
        RaycastHit up_unit2;

        LayerMask layerMask = LayerMask.GetMask("Default", "Ground", "OnlyGhostPassThrough", "Box");

        RaycastHit hit1;
        RaycastHit hit2;
        RaycastHit hit3;  // For the upward raycast
        bool boolHit1 = true, boolHit2 = true, boolHit3 = true;
        // Raycast to the right

        if (nearestBox) { 
            if (Physics.Raycast(nearestBox.transform.position, Vector3.right, out hit1, 1.5f, layerMask))
            {
                // Debug.Log("Hit right");
                Debug.DrawRay(nearestBox.transform.position, Vector3.right * hit1.distance, Color.red);
                boolHit1 = false;
            }
            // Raycast to the left
            if (Physics.Raycast(nearestBox.transform.position, Vector3.left, out hit2, 1.5f, layerMask))
            {
                boolHit2 = false;
                //Debug.Log("Hit left");
                Debug.DrawRay(nearestBox.transform.position, Vector3.left * hit2.distance, Color.red);
            }
            // Raycast upwards
            if (Physics.Raycast(nearestBox.transform.position, Vector3.up, out hit3, 1.5f, layerMask))
            {
                boolHit3 = false;
                // Debug.Log("Hit up");
                Debug.DrawRay(nearestBox.transform.position, Vector3.up * hit3.distance, Color.red);
            }
            if (boolHit1 && boolHit2 && boolHit3)
            {
                // Draw rays to show the directions we checked but did not hit anything
                Debug.DrawRay(nearestBox.transform.position, Vector3.right * 1.5f, Color.white);
                Debug.DrawRay(nearestBox.transform.position, Vector3.left * 1.5f, Color.white);
                Debug.DrawRay(nearestBox.transform.position, Vector3.up * 1.5f, Color.white);
                //Debug.Log("Did not Hit");
            }



            if (!Physics.Raycast(nearestBox.transform.position, Vector3.up, out up_unit1, 1.5f, layerMask))
            {

                //Debug.DrawRay(nearestBox.transform.position, Vector3.up * up_unit1.distance, Color.red, layerMask);
                direction = 1;
            }
            else if (!Physics.Raycast(nearestBox.transform.position, Vector3.left, out left, 1.5f, layerMask))
            {
                //Debug.DrawRay(nearestBox.transform.position, Vector3.left * left.distance, Color.red, layerMask);
                direction = 2;
            }
            else if (!Physics.Raycast(nearestBox.transform.position, Vector3.right, out right, 1.5f, layerMask))
            {

                //Debug.DrawRay(nearestBox.transform.position, Vector3.right * up_unit1.distance, Color.red, layerMask);
                direction = 3;
            }


            Vector3 rayOrigin = nearestBox.transform.position; // Your raycast origin
            float detectionRadius = 0.1f; // Small radius to detect overlap around the raycast origin
            LayerMask layerMask2 = LayerMask.GetMask("Default", "Ground");
            Collider[] hitColliders = Physics.OverlapSphere(rayOrigin, detectionRadius,layerMask2);
            int sum = 0;
            bool isInsideAnotherObject = false;
            foreach (Collider collider in hitColliders)
            {
                if (collider.gameObject.name != nearestBox.gameObject.name) // Check to exclude self
                {

                  
                    isInsideAnotherObject = true;
                    break;
                }
            }
           

            if (isInsideAnotherObject)
            {


                direction = 0;
            }
            
        
        
        }
        


    }


    void OnDrawGizmos()
    {if (nearestBox)
        {
            Gizmos.color = Color.red;
            Vector3 rayOrigin = nearestBox.transform.position;
            float detectionRadius = 0.1f;
            Gizmos.DrawWireSphere(rayOrigin, detectionRadius);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.KeypadEquals))
        {
            Debug.Log("Near box state is: " + catNearBox);
        }

        for (int i = nearbyBoxes.Count - 1; i >= 0; i--)
        {
            GameObject box = nearbyBoxes[i];
            if (box == null)
            {
                nearbyBoxes.Remove(box);
            }
        }
        
        if (nearestBox != null)
        {
            RaycastHit up_unit1;
            RaycastHit left;
            RaycastHit right;
            RaycastHit up_unit2;

            LayerMask layerMask = LayerMask.GetMask("Ground", "OnlyGhostPassThrough", "Box","Default");

            RaycastHit hit1;
            RaycastHit hit2;
            RaycastHit hit3;  // For the upward raycast
            bool boolHit1 = true, boolHit2= true, boolHit3 = true;
            // Raycast to the right
            if (Physics.Raycast(nearestBox.transform.position, Vector3.right, out hit1, 1.5f, layerMask))
            {
                // Debug.Log("Hit right");
                Debug.DrawRay(nearestBox.transform.position, Vector3.right * hit1.distance, Color.red);
                boolHit1 = false;
            }
            // Raycast to the left
            if (Physics.Raycast(nearestBox.transform.position, Vector3.left, out hit2, 1.5f, layerMask))
            {
                boolHit2 = false;
                //Debug.Log("Hit left");
                Debug.DrawRay(nearestBox.transform.position, Vector3.left * hit2.distance, Color.red);
            }
            // Raycast upwards
            if (Physics.Raycast(nearestBox.transform.position, Vector3.up, out hit3, 1.5f, layerMask))
            {
                boolHit3 = false;
                // Debug.Log("Hit up");
                Debug.DrawRay(nearestBox.transform.position, Vector3.up * hit3.distance, Color.red);
            }
            if (boolHit1 && boolHit2 && boolHit3)
            {
                // Draw rays to show the directions we checked but did not hit anything
                Debug.DrawRay(nearestBox.transform.position, Vector3.right * 1.5f, Color.white);
                Debug.DrawRay(nearestBox.transform.position, Vector3.left * 1.5f, Color.white);
                Debug.DrawRay(nearestBox.transform.position, Vector3.up * 1.5f, Color.white);
                //Debug.Log("Did not Hit");
            }



            if (!Physics.Raycast(nearestBox.transform.position, Vector3.up, out up_unit1, 1.5f, layerMask))
            {

                //Debug.DrawRay(nearestBox.transform.position, Vector3.up * up_unit1.distance, Color.red, layerMask);
                direction = 1;
            }
            else if (!Physics.Raycast(nearestBox.transform.position, Vector3.left, out left, 1.5f, layerMask))
            {
                //Debug.DrawRay(nearestBox.transform.position, Vector3.left * left.distance, Color.red, layerMask);
                direction = 2;
            }
            else if (!Physics.Raycast(nearestBox.transform.position, Vector3.right, out right, 1.5f, layerMask))
            {

                //Debug.DrawRay(nearestBox.transform.position, Vector3.right * up_unit1.distance, Color.red, layerMask);
                direction = 3;
            }
            /*else
            {
                GameObject object_up = up_unit1.transform.gameObject;

                int origlayer = object_up.layer;
                object_up.layer = 2;


                if (!Physics.Raycast(nearestBox.transform.position, Vector3.up, out up_unit2, 2.5f, layerMask))
                {
                    //Debug.DrawRay(nearestBox.transform.position, Vector3.right * up_unit2.distance, Color.red, layerMask);
                    direction = 4;
                }

                object_up.layer = origlayer;

            }*/
        }

        
           //Debug.LogError("Direction Location");
             //       Debug.LogError(direction);

        if (nearbyBoxes.Count > 0 && !inBox)
        {
            if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift) && !isJumping && !inBox)
            {
                nearestBox = GetNearestBox();

                if (direction > 0 && !FollowPlayer.dontMove) { 
                   
                    if (hss.getSuperState() == HasSuperStates.SuperState.GHOST)
                    {

                        parentBox = null;
                        //Debug.Log("Set parent box to null");
                    } else
                    {
                        parentBox = nearestBox;
                    }

                    rb.velocity = Vector3.zero;
                    boxRb.velocity = Vector3.zero;
                    StartCoroutine(JumpingAnimation(direction, false));
                
                    // we want to actually get into the box
                    // lerp the cat into the box
                    // do changes to switch it into a dead cat
                    // lerp the cat out of the box. upwards
                }
            }
        }

        if(!catNearBox && !inBox && hss.getSuperState() == HasSuperStates.SuperState.GHOST)
        {
            // if we're not near an existing box, we're not mid-anim, and we are a ghost
            // we can press shift to quickly lerp back to our parent box and become alive
            if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift) && !isJumping && !inBox)
            {
                Debug.Log("Trying to shift back");
                if (direction > 0 && !FollowPlayer.dontMove)
                {
                    rb.velocity = Vector3.zero;
                    boxRb.velocity = Vector3.zero;
                    StartCoroutine(TravelToParent(direction));
                }

            }

        }
    }

    private GameObject GetNearestBox()
    {
        float closestDist = float.MaxValue;
        GameObject closestBox = null;

        for (int i = nearbyBoxes.Count - 1; i >= 0; i--)
        {
            GameObject box = nearbyBoxes[i];
            if (box == null)
            {
                nearbyBoxes.Remove(box);
            }
        }

        foreach (GameObject box in nearbyBoxes)
        {
            if (box != null)
            {
                float dist = Vector2.Distance(transform.position, box.transform.position);
                if (dist < closestDist)
                {
                    dist = closestDist;
                    closestBox = box;
                }
            } 
        }

        return closestBox;
    } 

    private void OnTriggerEnter(Collider other)
    {
        //Debug.Log("Collision");
        if (other.CompareTag("Box ENTER"))
        {
            if (!nearbyBoxes.Contains(other.gameObject))
            {
                catNearBox = true;
                nearestBox = other.gameObject;
                nearbyBoxes.Add(nearestBox);
                Debug.Log("Box at " + nearestBox.transform.position + " has been added to the nearby box list.");
                Debug.Log("There are now " + nearbyBoxes.Count + " boxes in our list.");
                boxRb = nearestBox.GetComponentInParent<Rigidbody>();
                boxColl = nearestBox.transform.parent.GetComponent<BoxCollider>();
                //Debug.Log("Cat is touching box at pos " + getCurrentBoxPos());
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Box ENTER"))
        {
            
            nearbyBoxes.Remove(other.gameObject);
            Debug.Log("Box at " + other.gameObject.transform.position + " has been REMOVED. to the nearby box list.");
            Debug.Log("There are now " + nearbyBoxes.Count + " boxes in our list.");
            if (nearbyBoxes.Count == 0)
            {
                catNearBox = false;
            }
            
           
            inBox = false; // for testing rn
           // Debug.Log("Cat is no longer touching box");
        }
    }

    public IEnumerator TravelToParent(int direction)
    {
        float returnDuration = 1f;
        Vector2 targetLocation = parentBox.transform.position;
        Vector2 startLocation = transform.position;
        Vector2 aboveBoxPos = targetLocation + Vector2.up * 2.0f;

        float elapsedTime = 0.0f;
        //boxRb.isKinematic = true;
        catColl.enabled = false;
        GetComponent<BasicMovement>().enabled = false; // no moving 4 you

        // cat lerps to the box
        while (elapsedTime < returnDuration)
        {
            transform.position = Vector2.Lerp(startLocation, aboveBoxPos, (elapsedTime / returnDuration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        returnDuration = 0.2f;
        // cat "enters" box
        elapsedTime = 0.0f;
        while (elapsedTime < returnDuration)
        {
            transform.position = Vector2.Lerp(aboveBoxPos, targetLocation, elapsedTime / returnDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        yield return StartCoroutine(JumpingAnimation(direction, true));
        GetComponent<BasicMovement>().enabled = true;
        catColl.enabled = true;


    }


    IEnumerator JumpingAnimation(int direction, bool fromParent)
    {
        isJumping = true;
        inBox = true;
        EventBus.Publish<BeginBoxJumpEvent>(new BeginBoxJumpEvent());
        Vector2 priorPosition = transform.position;
        Vector2 boxPosition = nearestBox.transform.position;
        if (fromParent == true)
        {
            boxPosition = parentBox.transform.position;
        }
        Vector2 boxPeakPosition = boxPosition;
        Vector2 priorPeakPosition = boxPosition;
        switch (direction) {
            case 1:
                priorPeakPosition.y = boxPosition.y+1.5f;
                break;
            case 2:
                priorPeakPosition.x = boxPosition.x-1.5f;
                break;
            case 3:
                priorPeakPosition.x = boxPosition.x+1.5f;
                break;
            case 4:
                priorPeakPosition.y += boxPosition.y+ 1.5f;
                break;
        }

        // needs two vectors so we can jump up and then in
        
        boxPeakPosition.y += 1;

        Vector2 startPosition = transform.position;
        float elapsedTime = 0.0f;

        boxRb.isKinematic = true;


        // first we jump UP above the box
        EventBus.Publish<BeginBoxJumpEvent>(new BeginBoxJumpEvent());
        GetComponent<BasicMovement>().enabled = false;
        GetComponent<Collider>().enabled = false;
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
        sr.sortingLayerName = "Forestground";
        while (elapsedTime < jumpDuration)
        {
            transform.position = Vector2.Lerp(boxPeakPosition, boxPosition, (elapsedTime / jumpDuration));
            //Debug.Log(transform.position);
            //Debug.Log(boxPosition);
            //Debug.Log(elapsedTime / jumpDuration);
            transform.localScale = Vector2.Lerp(new Vector2(1,1), Vector2.zero, (elapsedTime / jumpDuration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        //transform.position = boxPosition;



        // change to dead
        hss.toggleState();
        elapsedTime = 0.0f;
        while (elapsedTime < 0.4f)
        {
            transform.position = boxPosition;
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        /*
        if (direction == 1 || direction == 4) { 
            if (Mathf.Abs(priorPosition.x - boxPosition.x) < 0.5f && boxPosition.y - priorPosition.y < 0.5f)
            {
                priorPosition.y += 1.5f;
            } else if (priorPosition.y < boxPosition.y - 0.5f)
            {
                priorPosition.y += 2.0f;
            }
        }*/

        // Send out state
        if (hss.state == HasSuperStates.SuperState.ALIVE)
        {
            EventBus.Publish<AliveEvent>(new AliveEvent());
            GetComponent<PressesButton>().enabled = true;
        }
        else
        {
            EventBus.Publish<DeadEvent>(new DeadEvent());
            GetComponent<PressesButton>().enabled = false;
        }
        elapsedTime = 0.0f;
        while (elapsedTime < jumpDuration)
        {
            transform.position = Vector2.Lerp(boxPosition, priorPeakPosition, (elapsedTime / jumpDuration));
            transform.localScale = Vector2.Lerp(Vector2.zero, new Vector2(1, 1), (elapsedTime / jumpDuration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        GetComponent<BasicMovement>().enabled = true;
        GetComponent<Collider>().enabled = true;
        /*
        elapsedTime = 0.0f;
        while (elapsedTime < jumpDuration)
        {
            transform.position = Vector2.Lerp(priorPeakPosition, priorPosition, (elapsedTime / jumpDuration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        */
        // aaand we're back!

        sr.sortingOrder = 20;
        isJumping = false;
        inBox = false;
        boxRb.isKinematic = false;
        direction = 0;
    }
}
