using System.Collections;
using UnityEngine;

public class PushableNew : MonoBehaviour
{
    Rigidbody rb;
    Vector3 basePosition;
    Vector3 targetPosition;
    bool playerTouching;
    GameObject player;

    Coroutine returnRoutine;
    Coroutine downRoutine;
    bool currentlyReturning;
    bool pushedDown;
    bool onTopOfObject;

    public float downForce = -3.5f; // how far we want the platform to move
    public float fallDuration = 0.2f; // how long to fall  for
    public float returnDuration = 1f; // how long to return
    public float delayBeforeReturn = 0.2f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        basePosition = transform.position;
        targetPosition = basePosition + new Vector3(0f, downForce, 0f);
        playerTouching = false;
        currentlyReturning = false;
        pushedDown = false;
        onTopOfObject = false;
    }

    void FixedUpdate()
    {
        if (transform.position == basePosition)
        {
            currentlyReturning = false;
        }
    }

    IEnumerator LerpPosition(Vector3 targetPosition, float duration)
    {
        if(targetPosition != basePosition)
        {
            Debug.Log("Entering downward movement");
        }
        
        Vector3 startPosition = transform.position;
        float elapsedTime = 0.0f;
        while (elapsedTime < duration)
        {
            transform.position = Vector3.Lerp(startPosition, targetPosition, (elapsedTime / duration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.position = targetPosition;
    }

    IEnumerator ReturnToBase()
    {
        Debug.Log("Entering upward movement. Playertouching is " + playerTouching); // STOP RETURNING!!!!!
        currentlyReturning = true;
        yield return StartCoroutine(LerpPosition(basePosition, returnDuration));
        currentlyReturning = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            if (collision.transform.position.y > transform.position.y)
            {
                if (collision.transform.GetComponent<HasSuperStates>().getSuperState() == HasSuperStates.SuperState.ALIVE)
                {
                    Debug.Log("Player is touching the platform");
                    Debug.Log("Target Position (OnCollisionEnter): " + targetPosition);
                    Debug.Log("Base Position (OnCollisionEnter): " + basePosition);

                    playerTouching = true;
                    player = collision.gameObject;

                    player.transform.parent = transform;

                    if (returnRoutine != null)
                    {
                        StopAllCoroutines();
                        //StopCoroutine(returnRoutine);
                        returnRoutine = null;
                        currentlyReturning = false;
                    }

                    if (!pushedDown && !onTopOfObject)
                    {
                        pushedDown = true;
                        Debug.Log("Coroutine push down starting");
                        StartCoroutine(LerpPosition(targetPosition, fallDuration));
                    }
                }
            }
        } else
        {
            if (collision.transform.position.y <= transform.position.y)
            {
                onTopOfObject = true;
                Debug.Log("ontopofobject is " + onTopOfObject);
                if (playerTouching)
                {
                    StopAllCoroutines();
                    returnRoutine = null;
                    currentlyReturning = false;
                }
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            Debug.Log("Player is no longer touching the platform");
            playerTouching = false;
            pushedDown = false; 

            if (player != null && player.transform.parent == transform)
            {
                player.transform.parent = null;
                player = null;
            }

            StartCoroutine(WaitToCheck());
        }
        else
        {
            onTopOfObject = false;
            Debug.Log("ontopofobject is " + onTopOfObject);
            StartCoroutine(WaitToCheck());
        }
    }

    IEnumerator WaitToCheck()
    {
        yield return new WaitForSeconds(delayBeforeReturn);
        //Debug.Log("Waiting to check to return. is it currently returning? " + currentlyReturning + " and is the player touching " + playerTouching);
        if (transform.position != basePosition && !currentlyReturning && !playerTouching)
        {
            returnRoutine = StartCoroutine(ReturnToBase());
        }
    }
}