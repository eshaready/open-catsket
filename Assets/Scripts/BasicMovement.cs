using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ArrowKeyMovement : MonoBehaviour
{
    Rigidbody rb;
    public float movementSpeed = 3f;
    public float jumpSpeed = 1f;
    public float maxSpeed = 5f;
    bool on_ground;
    bool jumping;
    bool stopjumping;
    public float horizontalInAirDampening = 0.9f;
    public float fallFactor = 3.0f;

    // Start is called before the first frame update
    void Start()
    {
        on_ground = false;
        jumping = false;
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateHorizontal();
        CheckIfGrounded();
        //if (Input.GetKeyDown(KeyCode.Space))
        //{
        //    Debug.Log("trying to jump, on ground is" + on_ground);
        //}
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
        else if (horizontal_velocity < maxSpeed * -1)
        {
            horizontal_velocity = maxSpeed * -1;
        }
        if (!on_ground)
        {
            horizontal_velocity *= horizontalInAirDampening;
        }
        rb.velocity = new Vector2(horizontal_velocity, rb.velocity.y);
    }

    //private void OnCollisionEnter(Collision collision)
    //{
    //    //Debug.Log("Player ran into " + collision.gameObject);
    //    if ((collision.transform.CompareTag("Ground") || collision.transform.CompareTag("Box")) && !on_ground)
    //    {
    //        EventBus.Publish<JumpEvent>(new JumpEvent(false));
    //        on_ground = true;
    //        jumping = false;
    //    }
    //}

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
        } else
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
                    Debug.Log("Detected the ground/box, publishing that jumping ended");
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
