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

    private void OnCollisionEnter(Collision collision)
    {
        //Debug.Log("Player ran into " + collision.gameObject);
        if (collision.transform.CompareTag("Ground") && !on_ground)
        {
            EventBus.Publish<JumpEvent>(new JumpEvent(false));
            on_ground = true;
            jumping = false;
        }
    }
}
