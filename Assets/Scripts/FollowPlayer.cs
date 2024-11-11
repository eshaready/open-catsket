using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public float leewayX = 0.25f;
    public float leewayY = 0.5f;
    public float smoothSpeed = 0.033f;
    public float offsetY = 0;
    public float introTime = 1f;

    private GameObject player;
    private float minX, maxX, minY, maxY;
    private float previousPlayerX;

    void Start()
    {
        player = GameObject.FindWithTag("Player");
        GameObject[] groundObjects = GameObject.FindGameObjectsWithTag("Ground");

        minX = Mathf.Infinity;
        maxX = Mathf.NegativeInfinity;
        minY = Mathf.Infinity;
        maxY = Mathf.NegativeInfinity;

        foreach (GameObject ground in groundObjects)
        {
            Vector3 pos = ground.transform.position;
            minX = Mathf.Min(minX, pos.x);
            maxX = Mathf.Max(maxX, pos.x);
            minY = Mathf.Min(minY, pos.y);
            maxY = Mathf.Max(maxY, pos.y);
        }

        minX += 7;
        maxX -= 7;
        minY += 4;
        maxY -= 4;

        previousPlayerX = player.transform.position.x;
        StartCoroutine(MoveToDoorThenFollowPlayer());
    }

    private IEnumerator MoveToDoorThenFollowPlayer()
    {
        GameObject door = GameObject.Find("Door");
        if (door != null)
        {
            Vector3 doorPosition = new Vector3(
                Mathf.Clamp(door.transform.position.x, minX, maxX),
                Mathf.Clamp(door.transform.position.y, minY, maxY),
                -10
            );
            transform.position = doorPosition;
        }

        yield return new WaitForSeconds(introTime);
    }

    void Update()
    {
        if (Time.timeSinceLevelLoad < introTime)
            return;

        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
        {
            offsetY = 4f;
        }
        else if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
        {
            offsetY = -4f;
        }
        else
        {
            offsetY = 0f;
        }

        float targetX = transform.position.x;
        float targetY = transform.position.y;
        float playerX = player.transform.position.x;

        if (Mathf.Abs(playerX - transform.position.x) > leewayX)
        {
            targetX = playerX;
        }

        if (Mathf.Abs(player.transform.position.y - transform.position.y) > leewayY)
        {
            targetY = player.transform.position.y;
        }

        Vector3 desiredPosition = new Vector3(targetX, targetY + offsetY, -10);
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        smoothedPosition.x = Mathf.Clamp(smoothedPosition.x, minX, maxX);
        smoothedPosition.y = Mathf.Clamp(smoothedPosition.y, minY, maxY);
        transform.position = smoothedPosition;
    }
}
