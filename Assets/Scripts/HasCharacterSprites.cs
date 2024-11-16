using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HasCharacterSprites : MonoBehaviour
{
    SpriteRenderer sr;
    public Color color;

    public Color color_alive;
    public Color color_ghost;

    public Sprite[] ghostSpritesRight;
    public Sprite[] ghostSpritesLeft;

    public Sprite[] aliveSpritesRight;
    public Sprite[] aliveSpritesLeft;
    public Sprite[] aliveSpritesJumpingRight;
    public Sprite[] aliveSpritesJumpingLeft;
    public Sprite[] aliveIdleSpritesRight;
    public Sprite[] aliveIdleSpritesLeft;

    bool lastFacingRight;

    Sprite[] currentSprites;

    HasSuperStates.SuperState state;

    Rigidbody rb;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = transform.parent.GetComponent<Rigidbody>();
        currentSprites = aliveSpritesRight;
        lastFacingRight = true;
        StartCoroutine(Animate());
    }

    // Update is called once per frame
    void Update()
    {
        if (state == HasSuperStates.SuperState.ALIVE)
        {
            if (rb.velocity.x > 0.1)
            {
                currentSprites = aliveSpritesRight;
                lastFacingRight = true;
            }
            else if (rb.velocity.x < -0.1)
            {
                currentSprites = aliveSpritesLeft;
                lastFacingRight = false;
            } else
            {
                if (lastFacingRight)
                {
                    currentSprites = aliveIdleSpritesRight;
                } else
                {
                    currentSprites = aliveIdleSpritesLeft;
                }
            }
        } else
        {
            if (rb.velocity.x > 0.1)
            {
                currentSprites = ghostSpritesRight;
                lastFacingRight = true;
            } else if (rb.velocity.x < -0.1)
            {
                currentSprites = ghostSpritesLeft;
                lastFacingRight = false;
            }
            else
            {
                if (lastFacingRight)
                {
                    currentSprites = ghostSpritesRight;
                }
                else
                {
                    currentSprites = ghostSpritesLeft;
                }
            }
        }
    }

    IEnumerator Animate()
    {
        int index = 0;
        while (true)
        {
            index = (index + 1) % currentSprites.Length;
            sr.sprite = currentSprites[index];
            yield return new WaitForSeconds(0.2f);
        }
    }

    public void updateCharacterSpriteBasedOnState(HasSuperStates.SuperState _state)
    {
        state = _state;
        float ghostFloat = 0.08f;
        if (state == HasSuperStates.SuperState.GHOST)
        {
            transform.localPosition = new Vector3(0, ghostFloat, 0);
        } else
        {
            transform.localPosition = new Vector3(0, 0, 0);
        }
    }

    public bool FacingRight()
    {
        return lastFacingRight;
    }

    //private void updateCharacterColorBasedOnState(HasSuperStates.SuperState state)
    //{
    //    switch (state)
    //    {
    //        case HasSuperStates.SuperState.GHOST:
    //            color = color_ghost;
    //            break;
    //        case HasSuperStates.SuperState.ALIVE:
    //        default:
    //            color = color_alive;
    //            break;
    //    }
    //    sr.color = color;
    //}
}
