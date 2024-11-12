using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PushableTest : MonoBehaviour
{
    Rigidbody rb;
    Vector3 basePosition;
    bool playerTouching;
    GameObject player;

    Coroutine returnRoutine;
    bool currentlyReturning;
    bool pushedDown;

    public float downForce = 200f; // Increase the force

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
            rb.useGravity = true;
            rb.isKinematic = false;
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
            float duration = 0.2f; // Reduce duration to make the return faster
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
        yield return new WaitForSeconds(0.05f); // Reduce wait time for quicker response
        if (!pushedDown)
        {
            playerTouching = var;
        }
    }
}