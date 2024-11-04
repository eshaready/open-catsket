using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BasicMovement : MonoBehaviour
{
    Rigidbody rb;
    HasSuperStates hss;
    ConstantForce cf;

    float movementSpeed;
    float jumpSpeed;
    float maxSpeed;
    float horizontalInAirDampening;
    float fallFactor;

    public float aliveMovementSpeed = 2f;
    public float aliveJumpSpeed = 8f;
    public float aliveMaxSpeed = 4f;
    public float aliveHorizontalInAirDampening = 0.8f;
    public float aliveFallFactor = 3.0f;

    public float deadMovementSpeed = 1f;
    public float deadJumpSpeed = 9.5f;
    public float deadMaxSpeed = 3f;
    public float deadHorizontalInAirDampening = 1.0f;
    public float deadFallFactor = 1.0f;

    bool on_ground;
    bool jumping;
    bool climbing;
    bool stopjumping;

    HasSuperStates.SuperState currentState;

    // Start is called before the first frame update
    void Awake()
    {
        on_ground = false;
        jumping = false;
        climbing = false;
        rb = GetComponent<Rigidbody>();
        hss = GetComponent<HasSuperStates>();
        cf = GetComponent<ConstantForce>();

        movementSpeed = aliveMovementSpeed;
        jumpSpeed = aliveJumpSpeed;
        maxSpeed = aliveMaxSpeed;
        horizontalInAirDampening = aliveHorizontalInAirDampening;
        fallFactor = aliveFallFactor;

        currentState = hss.getSuperState();
    }

    // Update is called once per frame
    void Update()
    {
        currentState = hss.getSuperState();
        UpdateHorizontal();
        CheckIfGrounded();
        if (climbing)
        {
            if (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) {
                transform.position = transform.position + transform.up * Time.deltaTime * movementSpeed;
            }
            if(Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
            {
                transform.position = transform.position - transform.up * Time.deltaTime * movementSpeed;
            }
            if (Input.GetKeyDown(KeyCode.Space))
            {
                DisableClimb();
                EventBus.Publish<JumpEvent>(new JumpEvent());
                jumping = true;
                on_ground = false;

                if (currentState == HasSuperStates.SuperState.GHOST)
                {
                    cf.force = new Vector3(0, -10, 0);
                }
            }
        }
        else
        {
            if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) && on_ground)
            {
                EventBus.Publish<JumpEvent>(new JumpEvent());
                jumping = true;
                on_ground = false;

                if (currentState == HasSuperStates.SuperState.GHOST)
                {
                    cf.force = new Vector3(0, -10, 0);
                }
            }
            if ((Input.GetKeyUp(KeyCode.Space) || Input.GetKeyUp(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.W)) && !on_ground)
            {
                stopjumping = true;
                if (currentState == HasSuperStates.SuperState.GHOST)
                {
                    cf.force = new Vector3(0, -5, 0);
                }
            }
        }
    }

    public void updatePhysicsBasedOnState(HasSuperStates.SuperState state)
    {
        switch (state)
        {
            case HasSuperStates.SuperState.GHOST:
                movementSpeed = deadMovementSpeed;
                jumpSpeed = deadJumpSpeed;
                maxSpeed = deadMaxSpeed;
                horizontalInAirDampening = deadHorizontalInAirDampening;
                fallFactor = deadFallFactor;
                gameObject.layer = LayerMask.NameToLayer("Ghost");
                rb.mass = 1f;
                cf.force = new Vector3(0, -10, 0);
                rb.useGravity = false;
                break;
            case HasSuperStates.SuperState.ALIVE:
            default:
                movementSpeed = aliveMovementSpeed;
                jumpSpeed = aliveJumpSpeed;
                maxSpeed = aliveMaxSpeed;
                horizontalInAirDampening = aliveHorizontalInAirDampening;
                fallFactor = aliveFallFactor;
                gameObject.layer = LayerMask.NameToLayer("Default");
                rb.mass = 10f;
                rb.useGravity = true;
                cf.force = new Vector3(0, -12, 0);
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
        if (on_ground && (horizontal_velocity < -0.1 || horizontal_velocity > 0.1))
        {

            EventBus.Publish<RunEvent>(new RunEvent());
        }

        rb.velocity = new Vector2(horizontal_velocity, rb.velocity.y);
    }

    void CheckIfGrounded()
    {
        RaycastHit hit1;
        RaycastHit hit2;
        RaycastHit hit3;
        RaycastHit hit4;
        RaycastHit hit5;
        RaycastHit hit6;
        RaycastHit hit7;
        RaycastHit hit8;
        RaycastHit hit9;

        Physics.Raycast(transform.position, new Vector3(0, -0.5f, 0), out hit1, 0.6f);
        Physics.Raycast(transform.position - new Vector3(-0.4f, 0, 0), new Vector3(0, -0.5f, 0), out hit2, 0.6f);
        Physics.Raycast(transform.position - new Vector3(-0.25f, 0, 0), new Vector3(0, -0.5f, 0), out hit3, 0.6f);
        Physics.Raycast(transform.position - new Vector3(-0.1f, 0, 0), new Vector3(0, -0.5f, 0), out hit4, 0.6f);
        Physics.Raycast(transform.position - new Vector3(-0.5f, 0, 0), new Vector3(0, -0.5f, 0), out hit5, 0.6f);
        Physics.Raycast(transform.position + new Vector3(-0.5f, 0, 0), new Vector3(0, -0.5f, 0), out hit6, 0.6f);
        Physics.Raycast(transform.position + new Vector3(-0.4f, 0, 0), new Vector3(0, -0.5f, 0), out hit7, 0.6f);
        Physics.Raycast(transform.position + new Vector3(-0.25f, 0, 0), new Vector3(0, -0.5f, 0), out hit8, 0.6f);
        Physics.Raycast(transform.position + new Vector3(-0.1f, 0, 0), new Vector3(0, -0.5f, 0), out hit9, 0.6f);

        Debug.DrawRay(transform.position, new Vector3(0, -0.6f, 0), Color.blue);
        Debug.DrawRay(transform.position - new Vector3(-0.5f, 0, 0), new Vector3(0, -0.6f, 0), Color.blue);
        Debug.DrawRay(transform.position - new Vector3(-0.4f, 0, 0), new Vector3(0, -0.6f, 0), Color.blue);
        Debug.DrawRay(transform.position - new Vector3(-0.25f, 0, 0), new Vector3(0, -0.6f, 0), Color.blue);
        Debug.DrawRay(transform.position - new Vector3(-0.1f, 0, 0), new Vector3(0, -0.6f, 0), Color.blue);
        Debug.DrawRay(transform.position + new Vector3(-0.5f, 0, 0), new Vector3(0, -0.6f, 0), Color.blue);
        Debug.DrawRay(transform.position + new Vector3(-0.4f, 0, 0), new Vector3(0, -0.6f, 0), Color.blue);
        Debug.DrawRay(transform.position + new Vector3(-0.25f, 0, 0), new Vector3(0, -0.6f, 0), Color.blue);
        Debug.DrawRay(transform.position + new Vector3(-0.1f, 0, 0), new Vector3(0, -0.6f, 0), Color.blue);

        if (CheckColliderGrounded(hit1) || CheckColliderGrounded(hit2) || CheckColliderGrounded(hit3) || CheckColliderGrounded(hit4) || CheckColliderGrounded(hit5)
            || CheckColliderGrounded(hit6) || CheckColliderGrounded(hit7) || CheckColliderGrounded(hit8) || CheckColliderGrounded(hit9))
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
            // alive cat can jump if on ghost-passable ground. it treats it the same as standard ground while alive, essentially.

            if (hit.collider.transform.CompareTag("Ground") || hit.collider.transform.CompareTag("Box") ||
                (hit.collider.transform.CompareTag("GhostGround") && currentState == HasSuperStates.SuperState.ALIVE))
            {
                if (!on_ground)
                {
                    
                    //Debug.Log("Detected the ground/box, publishing that jumping ended");
                    EventBus.Publish<GroundedEvent>(new GroundedEvent());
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

    void EnableClimb()
    {
        Debug.Log("CLIMB ENABLED");
        climbing = true;
        rb.useGravity = false;
        cf.force = new Vector3(0,0,0);
        rb.velocity = new Vector3(0,0,0);
    }

    void DisableClimb()
    {
        Debug.Log("CLIMB DISABLED");
        climbing = false;
        rb.useGravity = true;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.GetComponent<Climbable>() != null)
        {
            if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
            {
                EnableClimb();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.GetComponent<Climbable>() != null)
        {
            DisableClimb();
        }
    }

    private void OnCollisionStay(Collision other)
    {
        if (other.gameObject.GetComponent<Climbable>() != null)
        {
            if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
            {
                EnableClimb();
            }
        }
    }

    private void OnCollisionExit(Collision other)
    {
        if (other.gameObject.GetComponent<Climbable>() != null)
        {
            DisableClimb();
        }
    }
}
