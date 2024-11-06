using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PushablePlatform : MonoBehaviour
{
    Rigidbody rb;
    Vector3 basePosition;
    bool playerTouching;

    Coroutine returnRoutine;
    bool currentlyReturning;
    bool pushedDown;

    public float downForce = -20f;

    // Start is called before the first frame update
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
        if (playerTouching)
        {
            //rb.useGravity = true;
            //rb.isKinematic = false;
            rb.AddForce(Physics.gravity * downForce, ForceMode.Acceleration);
            if (returnRoutine != null)
            {
                StopCoroutine(returnRoutine);
                currentlyReturning = false;
            }
        }
        else
        {
            //rb.useGravity = false;
            //rb.isKinematic = true;
            rb.velocity = Vector3.zero;
            if (transform.position != basePosition && !currentlyReturning)
            {
                returnRoutine = StartCoroutine(ReturnToBase());
            }
        }
    }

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

    private void OnCollisionExit(Collision collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            pushedDown = false;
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
