using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PushablePlatform : MonoBehaviour
{
    Rigidbody rb;
    Vector3 basePosition;
    bool playerTouching;
    GameObject player;


    Coroutine returnRoutine;
    bool currentlyReturning;
    bool pushedDown;


    public float downForce = -20f;

    // Start is called before the first frame update

    // if cat is colliding on top of platform, start coroutine
    // invis gameobject that is where platform should be-- lerp down
    // when cat stops colliding, move the platform back up
    // platform childed to this gameobject
    // unity animation curves to give it the.. u know. the animation. 
    // lerp takes in anim curve

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        basePosition = transform.position;
        playerTouching = false;
        currentlyReturning = false;
        pushedDown = false;
    }

    void FixedUpdate()
    {
        //CheckCatOnPlatform();
        if (playerTouching)
        {
            rb.useGravity = true;
            rb.isKinematic = false;
            //rb.AddForce(Physics.gravity * downForce, ForceMode.Acceleration);
            Vector3 downVector = new Vector3(0f, downForce, 0f);
            rb.AddForce(downVector, ForceMode.Force);

            if (returnRoutine != null)
            {
                StopCoroutine(returnRoutine);
                currentlyReturning = false;
            }

          
        }
        else
        {
            rb.useGravity = false;
            rb.isKinematic = true;
            //rb.velocity = Vector3.zero;
            if (transform.position != basePosition && !currentlyReturning)
            {
                returnRoutine = StartCoroutine(ReturnToBase());
            }
        }
    }
    
    /*
    void CheckCatOnPlatform()
    {
        RaycastHit hit;
        Vector3 origin = new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z); 
        if (Physics.Raycast(origin, Vector3.down, out hit, 1.5f)) 
        {
            if (hit.transform.CompareTag("Player"))
            {
                playerTouching = true;
                pushedDown = true;
            }
        }
        else
        {
            pushedDown = false;
            playerTouching = false;
        }
    }
    */

    IEnumerator ReturnToBase()
    {
        if (transform.position != basePosition)
        {
            currentlyReturning = true;
            Vector3 startPosition = transform.position;
            float elapsedTime = 0.0f;
            float duration = 1.0f;
            while (elapsedTime < duration)
            {
                transform.position = Vector2.Lerp(startPosition, basePosition, (elapsedTime / duration));
                elapsedTime += Time.deltaTime;
                yield return null;
            }
        }
        currentlyReturning = false;
    }

    
    private void OnCollisionStay(Collision collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            if (collision.transform.GetComponent<HasSuperStates>().getSuperState() == HasSuperStates.SuperState.ALIVE)
            {
                playerTouching = true;
                player = collision.gameObject;
                pushedDown = true;

                player.transform.parent = transform;
            }
        }

    }
    /*
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            if (collision.transform.GetComponent<HasSuperStates>().getSuperState() == HasSuperStates.SuperState.ALIVE)
            {
                playerTouching = true;
                pushedDown = true;
            }
        }
    }
    */

    
    private void OnCollisionExit(Collision collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            pushedDown = false;
            if (player != null && player.transform.parent == transform)
            {
                player.transform.parent = null;
                player = null;  
            }
            StartCoroutine(WaitToCheck(false));
        }
    }


    IEnumerator WaitToCheck(bool var)
    {
        yield return new WaitForSeconds(0.3f);
        if (!pushedDown)
        {
            playerTouching = var;
        }
    }
    
    
}
