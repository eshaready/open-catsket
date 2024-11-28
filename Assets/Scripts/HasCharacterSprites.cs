using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HasCharacterSprites : MonoBehaviour
{
    SpriteRenderer sr;

    public Sprite[] ghostSpritesRight;
    public Sprite[] ghostSpritesLeft;
    public Sprite[] ghostSpritesJumpingRight;
    public Sprite[] ghostSpritesJumpingLeft;

    public Sprite[] aliveSpritesRight;
    public Sprite[] aliveSpritesLeft;
    public Sprite[] aliveSpritesJumpingRight;
    public Sprite[] aliveSpritesJumpingLeft;
    public Sprite[] aliveIdleSpritesRight;
    public Sprite[] aliveIdleSpritesLeft;
    public Sprite[] aliveSpritesFallingRight;
    public Sprite[] aliveSpritesFallingLeft;

    public Sprite[] aliveDeathSpritesRight;
    public Sprite[] aliveDeathSpritesLeft;
    public Sprite[] ghostDeathSpritesRight;
    public Sprite[] ghostDeathSpritesLeft;

    bool lastFacingRight;
    bool isJumping = false;
    bool isDead;
    bool ghostDead = false;

    Sprite[] currentSprites;

    HasSuperStates.SuperState state;

    Rigidbody rb;

    float animDelay = 0.2f;
    int index;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = transform.parent.GetComponent<Rigidbody>();
        EventBus.Subscribe<JumpEvent>(JumpSprite);
        EventBus.Subscribe<GroundedEvent>(GroundedSprite);
        EventBus.Subscribe<TrueDeadEvent>(DeadSprite);
        currentSprites = aliveSpritesRight;
        lastFacingRight = true;
        isDead = false;
        StartCoroutine(Animate());
    }

    // Update is called once per frame
    void Update()
    {
        // Reset ghostDeath and isDead when transitioning back to alive state
        if (state == HasSuperStates.SuperState.ALIVE && ghostDead)
        {
            ghostDead = false;
            isDead = false;
        }

        // Determine the facing direction and sprite array based on velocity and state
        if (state == HasSuperStates.SuperState.ALIVE)
        {
            if (rb.velocity.x > 0.1)
            {
                lastFacingRight = true;
                currentSprites = GetAliveSprites();
            }
            else if (rb.velocity.x < -0.1)
            {
                lastFacingRight = false;
                currentSprites = GetAliveSprites();
            }
            else
            {
                if (lastFacingRight)
                {
                    currentSprites = GetAliveSprites();
                }
                else
                {
                    currentSprites = GetAliveSprites();
                }
            }
        }
        else // GHOST state
        {
            if (rb.velocity.x > 0.1)
            {
                lastFacingRight = true;
                if (isJumping && !isDead)
                {
                    currentSprites = ghostSpritesJumpingRight;
                }
                else
                {
                    currentSprites = isDead ? ghostDeathSpritesRight : ghostSpritesRight;
                }
                
            }
            else if (rb.velocity.x < -0.1)
            {
                lastFacingRight = false;
                if (isJumping & !isDead)
                {
                    currentSprites = ghostSpritesJumpingLeft;
                } else
                {
                    currentSprites = isDead ? ghostDeathSpritesLeft : ghostSpritesLeft;
                }
            }
            else
            {
                if (lastFacingRight)
                {
                    currentSprites = isDead ? ghostDeathSpritesRight : ghostSpritesRight;
                }
                else
                {
                    currentSprites = isDead ? ghostDeathSpritesLeft : ghostSpritesLeft;
                }
            }
        }

    }

    private Sprite[] GetAliveSprites()
    {
        if (isDead)
        {
            return lastFacingRight ? aliveDeathSpritesRight : aliveDeathSpritesLeft;
        }
        else if (isJumping && rb.velocity.y >= 0)
        {
            return lastFacingRight ? aliveSpritesJumpingRight : aliveSpritesJumpingLeft;
        }
        else if (isJumping && rb.velocity.y < 0)
        {
            return lastFacingRight ? aliveSpritesFallingRight : aliveSpritesFallingLeft;
        }
        else if (lastFacingRight)
        {
            return rb.velocity.x != 0 ? aliveSpritesRight : aliveIdleSpritesRight;
        }
        else
        {
            return rb.velocity.x != 0 ? aliveSpritesLeft : aliveIdleSpritesLeft;
        }
    }

    IEnumerator Animate()
    {
        index = 0;
        while (true)
        {
            if (currentSprites == aliveSpritesLeft || currentSprites == aliveSpritesRight || isDead)
            {
                // faster animation for running
                animDelay = 0.1f;
            }
            else
            {
                animDelay = 0.2f;
            }

            if (currentSprites == aliveDeathSpritesRight || currentSprites == aliveDeathSpritesLeft
                || currentSprites == ghostDeathSpritesRight || currentSprites == ghostDeathSpritesLeft)
            {
                index += 1;
                if (index >= currentSprites.Length)
                {
                    index = currentSprites.Length - 1;
                }
            } else
            {
                index = (index + 1) % currentSprites.Length;
            }

            sr.sprite = currentSprites[index];
            yield return new WaitForSeconds(animDelay);
        }
    }

    public void updateCharacterSpriteBasedOnState(HasSuperStates.SuperState _state)
    {
        state = _state;
        float ghostFloat = 0.1f;
        if (state == HasSuperStates.SuperState.GHOST)
        {
            transform.localPosition = new Vector3(0, ghostFloat, 0);
            sr.color = new Color(1, 1, 1, 0.5f);
        } else
        {
            transform.localPosition = new Vector3(0, 0, 0);
            sr.color = new Color(1, 1, 1, 1.0f);
        }
    }

    public bool FacingRight()
    {
        return lastFacingRight;
    }

    void JumpSprite(JumpEvent e)
    {
        Debug.Log("Cat is now jumping");
        isJumping = true;
        
    }
    
    void GroundedSprite(GroundedEvent e)
    {
        if(isJumping == true)
        {
            Debug.Log("Cat has landed");
        }
        
        isJumping = false;
    }

    void DeadSprite(TrueDeadEvent e)
    {
        isDead = true;
        index = 0;
        if (state == HasSuperStates.SuperState.GHOST)
        {
            ghostDead = true;
        }
    }
}
