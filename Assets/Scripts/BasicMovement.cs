using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BasicMovement : MonoBehaviour
{
    Rigidbody rb;
    HasSuperStates hss;
    public float movementSpeed = 3f;
    public float jumpSpeed = 1f;
    public float maxSpeed = 5f;
    bool on_ground;
    bool jumping;
    bool stopjumping;
    public float horizontalInAirDampening = 0.9f;
    public float fallFactor = 4.0f;

    // Start is called before the first frame update
    void Awake()
    {
        on_ground = false;
        jumping = false;
        rb = GetComponent<Rigidbody>();
        hss = GetComponent<HasSuperStates>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateHorizontal();
        CheckIfGrounded();
        if (Input.GetKeyDown(KeyCode.Space) && on_ground)
        {
            EventBus.Publish<JumpEvent>(new JumpEvent(true));
            jumping = true;
            on_ground = false;
        }
        if (Input.GetKeyUp(KeyCode.Space) && !on_ground)
        {
            stopjumping = true;
        }
    }

    public void updatePhysicsBasedOnState(HasSuperStates.SuperState state)
    {
        switch (state)
        {
            case HasSuperStates.SuperState.GHOST:
                maxSpeed = 3f;
                fallFactor = 1.0f;
                break;
            case HasSuperStates.SuperState.ALIVE:
            default:
                maxSpeed = 5f;
                fallFactor = 4.0f;
                break;
        }
    }

    private void FixedUpdate()
    {
        if (jumping)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpSpeed);
            jumping = false;
        }
        else if (stopjumping)
        {
            if (rb.velocity.y > jumpSpeed / fallFactor)
            {
                rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y / fallFactor);
            }
            stopjumping = false;
        }
    }

    void UpdateHorizontal()
    {
        float horizontal_input = Input.GetAxisRaw("Horizontal");
        float horizontal_velocity = rb.velocity.x + horizontal_input * movementSpeed;
        if (horizontal_velocity > maxSpeed)
        {
            horizontal_velocity = maxSpeed;
        }
        else if (horizontal_velocity < -maxSpeed)
        {
            horizontal_velocity = -maxSpeed;
        }
        if (!on_ground)
        {
            horizontal_velocity *= horizontalInAirDampening;
        }
        rb.velocity = new Vector2(horizontal_velocity, rb.velocity.y);
    }

    void CheckIfGrounded()
    {
        RaycastHit hit1;
        RaycastHit hit2;
        RaycastHit hit3;

        Physics.Raycast(transform.position, new Vector3(0, -0.5f, 0), out hit1, 0.5f);
        Physics.Raycast(transform.position - new Vector3(-0.5f, 0, 0), new Vector3(0, -0.5f, 0), out hit2, 0.5f);
        Physics.Raycast(transform.position + new Vector3(-0.5f, 0, 0), new Vector3(0, -0.5f, 0), out hit3, 0.5f);

        Debug.DrawRay(transform.position, new Vector3(0, -0.5f, 0), Color.blue);
        Debug.DrawRay(transform.position - new Vector3(-0.5f, 0, 0), new Vector3(0, -0.5f, 0), Color.blue);
        Debug.DrawRay(transform.position + new Vector3(-0.5f, 0, 0), new Vector3(0, -0.5f, 0), Color.blue);

        if (CheckColliderGrounded(hit1) || CheckColliderGrounded(hit2) || CheckColliderGrounded(hit3))
        {
            on_ground = true;
        }
        else
        {
            on_ground = false;
        }
    }

    bool CheckColliderGrounded(RaycastHit hit)
    {
        if (hit.collider != null)
        {
            if (hit.collider.transform.CompareTag("Ground") || hit.collider.transform.CompareTag("Box"))
            {
                if (!on_ground)
                {
                    if (hit.collider.transform.CompareTag("Box"))
                    {
                        Debug.Log("landed on box");
                        hss.toggleState();
                    }
                    //Debug.Log("Detected the ground/box, publishing that jumping ended");
                    EventBus.Publish<JumpEvent>(new JumpEvent(false));
                }
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            //removing this actually allows double jumps lol
            return false;
        }
    }
}
