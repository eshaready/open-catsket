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

    Sprite[] currentSprites;

    HasSuperStates.SuperState state;

    Rigidbody rb;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = transform.parent.GetComponent<Rigidbody>();
        currentSprites = aliveSpritesRight;
        StartCoroutine(Animate());
    }

    // Update is called once per frame
    void Update()
    {
        if (state == HasSuperStates.SuperState.ALIVE)
        {
            // the quaternion rotation lines & this transform setting are just bc rn our alive cat capsule is rotated 90 degrees lol
            transform.localScale = new Vector3(0.57f, 0.57f, 0.57f);
            transform.rotation = Quaternion.Euler(0, 0, 90);
            if (rb.velocity.x >= 0)
            {
                if (rb.velocity.y == 0)
                {
                    currentSprites = aliveSpritesRight;
                } else
                {
                    currentSprites = aliveSpritesRight;
                }
            }
            else if (rb.velocity.x < 0)
            {
                if (rb.velocity.y == 0)
                {
                    currentSprites = aliveSpritesLeft;
                }
                else
                {
                    currentSprites = aliveSpritesLeft;
                }
            }
        } else
        {
            // the quaternion rotation lines & this transform setting are just bc rn our alive cat capsule is rotated 90 degrees lol
            transform.rotation = Quaternion.Euler(0, 0, 0);
            transform.localScale = new Vector3(2, 2, 2);
            if (rb.velocity.x >= 0)
            {
                currentSprites = ghostSpritesRight;
            } else
            {
                currentSprites = ghostSpritesLeft;
            }
        }
    }

    IEnumerator Animate()
    {
        int index = 0;
        while (true)
        {
            sr.sprite = currentSprites[index];
            index = (index + 1) % currentSprites.Length;
            yield return new WaitForSeconds(0.2f);
        }
    }

    public void updateCharacterSpriteBasedOnState(HasSuperStates.SuperState _state)
    {
        state = _state;
        updateCharacterColorBasedOnState(state);
    }

    private void updateCharacterColorBasedOnState(HasSuperStates.SuperState state)
    {
        switch (state)
        {
            case HasSuperStates.SuperState.GHOST:
                color = color_ghost;
                break;
            case HasSuperStates.SuperState.ALIVE:
            default:
                color = color_alive;
                break;
        }
        sr.color = color;
    }
}
