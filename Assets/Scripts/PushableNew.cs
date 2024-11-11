using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PushableNew : MonoBehaviour
{
    Rigidbody rb;
    Vector3 basePosition;
    bool playerTouching;
    public GameObject goal;
    public float downSpeed = 1f;
    

    Coroutine returnRoutine;
    Coroutine downRoutine;
    bool currentlyReturning;
    bool pushedDown;

    public float downForce = -20f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        basePosition = transform.position;
        playerTouching = false;
        currentlyReturning = false;
        pushedDown = false;
        
    }


    IEnumerator LowerPlatform()
    {
        Debug.Log("Lowering Platform");
        rb.isKinematic = true;
        float elapsedTime = 0.0f;
        Vector3 startPosition = basePosition;
        Vector3 currentPosition = transform.position;
        Vector3 endPosition = goal.transform.position;

        float firstHalf = (currentPosition.y - startPosition.y);
        float secondHalf = (endPosition.y - startPosition.y);
        float percentDown = firstHalf / secondHalf;

        elapsedTime = percentDown * downSpeed;

        while (elapsedTime < downSpeed)
        {
            transform.position = Vector3.Lerp(currentPosition, endPosition, (elapsedTime / downSpeed));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        //transform.position = endPosition; // Ensure it reaches the exact end position
        downRoutine = null;
        pushedDown = true;
    }

    IEnumerator ReturnToBase()
    {
        Debug.Log("Returning Platform");
        currentlyReturning = true;
        Vector3 startPosition = transform.position;
        float elapsedTime = 0.0f;
        float duration = 1.0f;

        while (elapsedTime < duration)
        {
            transform.position = Vector3.Lerp(startPosition, basePosition, (elapsedTime / duration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        //transform.position = basePosition; // Ensure it returns to the exact base position
        currentlyReturning = false;
        rb.isKinematic = false;
        returnRoutine = null;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            var playerSuperState = collision.transform.GetComponent<HasSuperStates>().getSuperState();
            if (playerSuperState == HasSuperStates.SuperState.ALIVE)
            {
                if(returnRoutine != null)
                {
                    StopCoroutine(returnRoutine);
                }
                
                playerTouching = true;
                
                downRoutine = StartCoroutine(LowerPlatform());
                // lerp from startposition to end position
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            if(downRoutine != null)
            {
                StopCoroutine(downRoutine);
            }
            
            playerTouching = false;
            returnRoutine = StartCoroutine(ReturnToBase());
            //StartCoroutine(WaitToCheck(false));
            // lerp from endposition (or wherever we are) to startposition
        }
    }

    IEnumerator WaitToCheck(bool var)
    {
        yield return new WaitForSeconds(0.3f);
        playerTouching = var;
    }
}
