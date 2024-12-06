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
    float maxSpeed;
    float horizontalInAirDampening;
    float fallFactor;

    public float aliveMovementSpeed = 2f;
    public float aliveMaxSpeed = 4f;
    public float aliveHorizontalInAirDampening = 0.75f;

    public float deadMovementSpeed = 1f;
    public float deadMaxSpeed = 3f;
    public float deadHorizontalInAirDampening = .1f;

    private float coyoteTime = 0.2f;
    private float coyoteTimeCounter;

    bool on_ground;
    bool climbing;
    bool stopjumping;
    bool justJumped;

    public bool spaceDisabled;

    enum GroundState
    {
        GROUNDED, JUMPING, UPWARDS, DOWNWARDS
    }
    GroundState groundState = GroundState.GROUNDED;


    HasSuperStates.SuperState currentState;

    // Start is called before the first frame update
    void Awake()
    {
        on_ground = false;
        climbing = false;
        justJumped = true;
        spaceDisabled = false;
        rb = GetComponent<Rigidbody>();
        hss = GetComponent<HasSuperStates>();
        cf = GetComponent<ConstantForce>();

        movementSpeed = aliveMovementSpeed;
        maxSpeed = aliveMaxSpeed;
        horizontalInAirDampening = aliveHorizontalInAirDampening;

        currentState = hss.getSuperState();

        EventBus.Subscribe<JumpEvent>(JumpCalcs);
    }

    // Update is called once per frame
    void Update()
    {
        currentState = hss.getSuperState();
        UpdateHorizontal();
        CheckIfGrounded();

        if (on_ground)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else {
            coyoteTimeCounter -= Time.deltaTime;
        }

        if (FollowPlayer.dontMove)
        {
            return;
        }
        if (climbing)
        {
            if (Input.GetKey(KeyCode.Space)) {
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
                if (groundState == GroundState.GROUNDED)
                {
                    groundState = GroundState.JUMPING;
                }
                on_ground = false;
            }
        }
        else
        {
            if (((Input.GetKeyDown(KeyCode.Space) && !spaceDisabled) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) && coyoteTimeCounter > 0f && rb.useGravity == true)
            {
                EventBus.Publish<JumpEvent>(new JumpEvent());
                if (groundState == GroundState.GROUNDED)
                {
                    groundState = GroundState.JUMPING;
                }
                on_ground = false;
                justJumped = true;
            }
            if (!(Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) && coyoteTimeCounter <= 0f)
            {
                stopjumping = true;
            }
        }
    }

    public void updatePhysicsBasedOnState(HasSuperStates.SuperState state)
    {
        switch (state)
        {
            case HasSuperStates.SuperState.GHOST:
                movementSpeed = deadMovementSpeed;
                maxSpeed = deadMaxSpeed;
                horizontalInAirDampening = deadHorizontalInAirDampening;
                gameObject.layer = LayerMask.NameToLayer("Ghost");
                rb.mass = 2f;
                cf.force = new Vector3(0, -rb.mass, 0);
                rb.useGravity = true;
                break;
            case HasSuperStates.SuperState.ALIVE:
            default:
                movementSpeed = aliveMovementSpeed;
                maxSpeed = aliveMaxSpeed;
                horizontalInAirDampening = aliveHorizontalInAirDampening;
                gameObject.layer = LayerMask.NameToLayer("Player");
                rb.mass = 10f;
                cf.force = new Vector3(0, -rb.mass, 0);
                rb.useGravity = true;
                break;
        }
    }

    void JumpCalcs(JumpEvent e)
    {
        rb.velocity = new Vector3(rb.velocity.x, 7.25f, 0);
        cf.enabled = false;
    }

    private void FixedUpdate()
    {
        if (groundState == GroundState.UPWARDS)
        {
            if (rb.velocity.y < 0)
            {
                groundState = GroundState.DOWNWARDS;
            }
        }
        if (groundState == GroundState.JUMPING)
        {
            if (rb.velocity.y > 0)
            {
                groundState = GroundState.UPWARDS;
            }
        }

        if (currentState == HasSuperStates.SuperState.GHOST)
        {
            if (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
            {
                if (rb.velocity.y <= 0f)
                {
                    cf.enabled = false;
                    rb.velocity = new Vector3(rb.velocity.x, -.25f, 0);
                    rb.useGravity = false;
                }
            }
            else
            {
                rb.useGravity = true;
            }
        }
        if (stopjumping) 
        {
            rb.useGravity = true;
            cf.enabled = true;
            if (rb.velocity.y > 0)
            {
                rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * .75f);
            }
            else
            {
                stopjumping = false;
            }
        }
        if (on_ground)
        {
            rb.useGravity = true;
        }
    }

    void UpdateHorizontal()
    {
        float horizontal_input = Input.GetAxisRaw("Horizontal");
        float horizontal_velocity = rb.velocity.x + horizontal_input * movementSpeed;
        if (FollowPlayer.dontMove)
        {
            horizontal_velocity = 0f;
            horizontal_input = 0f;
        }
        else
        {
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
            else
            {
                if (horizontal_input < 0.03 && horizontal_input > -0.03)
                {
                    horizontal_velocity = 0f;
                }
                if ((horizontal_velocity < -0.1 || horizontal_velocity > 0.1))
                {
                    EventBus.Publish<RunEvent>(new RunEvent());
                }
            }
        }

        rb.velocity = new Vector2(horizontal_velocity, rb.velocity.y);

    }

    void CheckIfGrounded()
    {
        RaycastHit[] hits1;
        RaycastHit[] hits2;
        RaycastHit[] hits3;
        RaycastHit[] hits4;
        RaycastHit[] hits5;

        hits1 = Physics.RaycastAll(transform.position + new Vector3(-0.03f, 0, 0), new Vector3(0, -0.5f, 0), 0.45f);
        hits2 = Physics.RaycastAll(transform.position + new Vector3(-0.25f, 0, 0), new Vector3(0, -0.5f, 0), 0.35f);
        hits3 = Physics.RaycastAll(transform.position + new Vector3(-0.13f, 0, 0), new Vector3(0, -0.5f, 0), 0.45f);
        hits4 = Physics.RaycastAll(transform.position - new Vector3(-0.19f, 0, 0), new Vector3(0, -0.5f, 0), 0.35f);
        hits5 = Physics.RaycastAll(transform.position - new Vector3(-0.07f, 0, 0), new Vector3(0, -0.5f, 0), 0.45f);

        Debug.DrawRay(transform.position + new Vector3(-0.03f, 0, 0), new Vector3(0, -0.45f, 0), Color.blue);
        Debug.DrawRay(transform.position + new Vector3(-0.25f, 0, 0), new Vector3(0, -0.35f, 0), Color.blue);
        Debug.DrawRay(transform.position + new Vector3(-0.13f, 0, 0), new Vector3(0, -0.45f, 0), Color.blue);
        Debug.DrawRay(transform.position - new Vector3(-0.19f, 0, 0), new Vector3(0, -0.35f, 0), Color.blue);
        Debug.DrawRay(transform.position - new Vector3(-0.07f, 0, 0), new Vector3(0, -0.45f, 0), Color.blue);

        on_ground = false;
        foreach (RaycastHit hit in hits1)
        {
            if (CheckColliderGrounded(hit))
            {
                on_ground = true;
                break;
            }
        }

        foreach (RaycastHit hit in hits2)
        {
            if (CheckColliderGrounded(hit))
            {
                on_ground = true;
                break;
            }
        }

        foreach (RaycastHit hit in hits3)
        {
            if (CheckColliderGrounded(hit))
            {
                on_ground = true;
                break;
            }
        }

        foreach (RaycastHit hit in hits4)
        {
            if (CheckColliderGrounded(hit))
            {
                on_ground = true;
                break;
            }
        }

        foreach (RaycastHit hit in hits5)
        {
            if (CheckColliderGrounded(hit))
            {
                on_ground = true;
                break;
            }
        }
    }

    
    bool CheckColliderGrounded(RaycastHit hit)
    {
        if (hit.collider != null)
        {
            // alive cat can jump if on ghost-passable ground. it treats it the same as standard ground while alive, essentially.
            //Debug.Log("Is it grounded? It's hitting a " + hit.collider.tag);
            if (hit.collider.transform.CompareTag("Ground") || ((hit.collider.transform.CompareTag("GhostGround") ||
                hit.collider.transform.CompareTag("Box")) && currentState == HasSuperStates.SuperState.ALIVE))
            {
                if (!on_ground && rb.velocity.y <= 0.01)
                {

                    if (justJumped)
                    {
                        justJumped = false;
                        Debug.Log("Detected the ground/box, publishing that jumping ended");
                    }
                    if (groundState == GroundState.DOWNWARDS)
                    {
                        groundState = GroundState.GROUNDED;
                        EventBus.Publish<GroundedEvent>(new GroundedEvent());
                    }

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

