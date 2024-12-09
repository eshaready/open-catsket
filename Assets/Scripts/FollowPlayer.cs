using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public enum CameraState
    {
        TRANSITION,
        FOLLOW_PLAYER,
        FREECAM
    }

    public float leewayX = 0.25f;
    public float leewayY = 0.5f;
    public float offsetY = 0;
    private float smoothSpeed = 0.025f;
    private float introTime = 1f;

    public static bool useDoorTransition = true;
    public static bool dontMove = false;

    private GameObject player;
    private GameObject cat;
    private float minX, maxX, minY, maxY;
    private CameraState currentState = CameraState.TRANSITION;
    private float previousPlayerX;

    private Vector3 freeCamStartPosition;

    private bool isDoneFading = false;

    private GameObject cameraIndicator;

    void Start()
    {
        EventBus.Subscribe<DoneFadingEvent>(_DoneFading);
        player = GameObject.FindWithTag("Player");
        cat = GameObject.Find("Cat");

        cameraIndicator = GameObject.Find("CameraIndicator");
        if (cameraIndicator != null)
        {
            cameraIndicator.SetActive(false);
        }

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
        freeCamStartPosition = transform.position;

        Vector3 playerPosition = new Vector3(
            Mathf.Clamp(player.transform.position.x, minX, maxX),
            Mathf.Clamp(player.transform.position.y, minY, maxY) + offsetY,
            -10
        );

        this.transform.position = playerPosition;

        GameObject door = GameObject.Find("Door");
        Vector3 doorPosition = new Vector3(
           Mathf.Clamp(door.transform.position.x, minX, maxX),
           Mathf.Clamp(door.transform.position.y, minY, maxY),
           -10
        );
        this.transform.position = doorPosition;

        if (useDoorTransition)
        {
            this.transform.position = doorPosition;
        }
        else
        {
            this.transform.position = playerPosition;
        }

        currentState = CameraState.TRANSITION;
        TogglePlayerMovement(false);
        Debug.Log("Disable movement");
        dontMove = true;
    }

    void _DoneFading(DoneFadingEvent e)
    {
        isDoneFading = true;
        if (useDoorTransition)
        {
            useDoorTransition = false;
            StartCoroutine(MoveToDoorThenFollowPlayer());
        }
        else
        {
            Debug.Log("Enable movement");
            dontMove = false;
            TogglePlayerMovement(true);
            currentState = CameraState.FOLLOW_PLAYER;
        }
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
            this.transform.position = doorPosition;
            yield return new WaitForSeconds(introTime * 1.5f);
        }

        GameObject key = GameObject.Find("Key");
        if (key != null)
        {
            Vector3 keyPosition = new Vector3(
                Mathf.Clamp(key.transform.position.x, minX, maxX),
                Mathf.Clamp(key.transform.position.y, minY, maxY),
                -10
            );

            yield return MoveCameraToPosition(keyPosition, introTime * 1.5f);
            yield return new WaitForSeconds(introTime * 1.5f);
        }

        Vector3 playerPosition = new Vector3(
            Mathf.Clamp(player.transform.position.x, minX, maxX),
            Mathf.Clamp(player.transform.position.y, minY, maxY) + offsetY,
            -10
        );

        yield return MoveCameraToPosition(playerPosition, introTime * 1.5f);
        Debug.Log("Enable movement");
        dontMove = false;
        TogglePlayerMovement(true);
        currentState = CameraState.FOLLOW_PLAYER;
    }

    private IEnumerator MoveCameraToPosition(Vector3 targetPosition, float duration)
    {
        float elapsedTime = 0f;
        Vector3 startingPosition = transform.position;

        while (elapsedTime < duration)
        {
            float t = Mathf.SmoothStep(0, 1, elapsedTime / duration);
            transform.position = Vector3.Lerp(startingPosition, targetPosition, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPosition;
    }

    void LateUpdate()
    {
        if (Input.GetKeyDown(KeyCode.C) && currentState != CameraState.TRANSITION)
        {
            ToggleCameraState((currentState == CameraState.FREECAM) ? CameraState.FOLLOW_PLAYER : CameraState.FREECAM);
        }
        if (currentState == CameraState.FREECAM)
        {
            HandleFreeCamMovement();
        }
        else if (currentState == CameraState.FOLLOW_PLAYER)
        {
            FollowPlayerMovement();
        }
    }

    private void ToggleCameraState(CameraState c)
    {
        currentState = c;
        dontMove = (currentState != CameraState.FOLLOW_PLAYER);
        Debug.Log("Movement state is " + dontMove);

        if (currentState == CameraState.FREECAM)
        {
            EventBus.Publish<FreeCamEvent>(new FreeCamEvent());
        }
        if (cameraIndicator != null)
        {
            cameraIndicator.SetActive(currentState == CameraState.FREECAM);
        }
    }

    private void TogglePlayerMovement(bool movable)
    {
        if (cat == null)
        {
            return;
        }

        dontMove = !movable;
    }

    private void HandleFreeCamMovement()
    {
        float moveSpeed = 8f;
        float moveX = 0f;
        float moveY = 0f;

        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
        {
            EventBus.Publish<FreeCamMoveEvent>(new FreeCamMoveEvent());
            moveY = moveSpeed;
        }
        else if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
        {
            EventBus.Publish<FreeCamMoveEvent>(new FreeCamMoveEvent());
            moveY = -moveSpeed;
        }

        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            EventBus.Publish<FreeCamMoveEvent>(new FreeCamMoveEvent());
            moveX = -moveSpeed;
        }
        else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            EventBus.Publish<FreeCamMoveEvent>(new FreeCamMoveEvent());
            moveX = moveSpeed;
        }

        Vector3 move = new Vector3(moveX, moveY, 0f);
        Vector3 newPosition = transform.position + move * Time.deltaTime;

        newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);
        newPosition.y = Mathf.Clamp(newPosition.y, minY, maxY);
        transform.position = newPosition;
    }

    private void FollowPlayerMovement()
    {
        if (dontMove)
            return;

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
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime * 100);

        smoothedPosition.x = Mathf.Clamp(smoothedPosition.x, minX, maxX);
        smoothedPosition.y = Mathf.Clamp(smoothedPosition.y, minY, maxY);
        transform.position = smoothedPosition;
    }
}
