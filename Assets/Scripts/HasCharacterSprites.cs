using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HasCharacterSprites : MonoBehaviour
{
    SpriteRenderer sr;

    public Sprite[] ghostSpritesRight;
    public Sprite[] ghostSpritesLeft;

    public Sprite[] aliveSpritesRight;
    public Sprite[] aliveSpritesLeft;
    public Sprite[] aliveSpritesJumpingRight;
    public Sprite[] aliveSpritesJumpingLeft;
    public Sprite[] aliveIdleSpritesRight;
    public Sprite[] aliveIdleSpritesLeft;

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

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = transform.parent.GetComponent<Rigidbody>();
        //EventBus.Subscribe<JumpEvent>(JumpSprite);
        //EventBus.Subscribe<GroundedEvent>(GroundedSprite);
        EventBus.Subscribe<TrueDeadEvent>(DeadSprite);
        currentSprites = aliveSpritesRight;
        lastFacingRight = true;
        isDead = false;
        StartCoroutine(Animate());
    }

    // Update is called once per frame
    void Update()
    {
        if (state == HasSuperStates.SuperState.ALIVE)
        {
            if (ghostDead)
            {
                ghostDead = false;
                isDead = false;
            }

            if (rb.velocity.x > 0.1)
            {
                if (!isDead)
                {
                    currentSprites = aliveSpritesRight;
                } else
                {
                    currentSprites = aliveDeathSpritesRight;
                }
                lastFacingRight = true;
            }
            else if (rb.velocity.x < -0.1)
            {
                if (!isDead)
                {
                    currentSprites = aliveSpritesLeft;
                }
                else
                {
                    currentSprites = aliveDeathSpritesLeft;
                }
                lastFacingRight = false;
            }
            else
            {
                if (lastFacingRight)
                {
                    if (!isDead)
                    {
                        currentSprites = aliveIdleSpritesRight;
                    }
                    else
                    {
                        currentSprites = aliveDeathSpritesRight;
                    }
                }
                else
                {
                    if (!isDead)
                    {
                        currentSprites = aliveIdleSpritesLeft;
                    }
                    else
                    {
                        currentSprites = aliveDeathSpritesLeft;
                    }
                }
            }
            
        }
        else
        {
            if (rb.velocity.x > 0.1)
            {
                if (!isDead)
                {
                    currentSprites = ghostSpritesRight;
                }
                else
                {
                    currentSprites = ghostDeathSpritesRight;
                }
                lastFacingRight = true;
            }
            else if (rb.velocity.x < -0.1)
            {
                if (!isDead)
                {
                    currentSprites = ghostSpritesLeft;
                }
                else
                {
                    currentSprites = ghostDeathSpritesLeft;
                }
                lastFacingRight = false;
            }
            else
            {
                if (lastFacingRight)
                {
                    if (!isDead)
                    {
                        currentSprites = ghostSpritesRight;
                    }
                    else
                    {
                        currentSprites = ghostDeathSpritesRight;
                    }
                }
                else
                {
                    if (!isDead)
                    {
                        currentSprites = ghostSpritesLeft;
                    }
                    else
                    {
                        currentSprites = ghostDeathSpritesLeft;
                    }
                }
            }
        }
    
    }

    IEnumerator Animate()
    {
        int index = 0;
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
            index = (index + 1) % currentSprites.Length;
            if (isDead && state == HasSuperStates.SuperState.GHOST)
            {
                animDelay = 0.0f;
                if (index == 5) {
                    index = 0;
                }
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
        Debug.Log("Cat has landed");
        isJumping = false;
    }

    void DeadSprite(TrueDeadEvent e)
    {
        isDead = true;
        if (state == HasSuperStates.SuperState.GHOST)
        {
            ghostDead = true;
        }
    }
}
