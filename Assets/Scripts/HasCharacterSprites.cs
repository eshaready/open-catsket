using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HasCharacterSprites : MonoBehaviour
{
    SpriteRenderer sr;
    public Color color;

    public Color color_alive;
    public Color color_ghost;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void updateCharacterSpriteBasedOnState(HasSuperStates.SuperState state)
    {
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
