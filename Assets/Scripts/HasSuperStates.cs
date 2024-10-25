using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HasSuperStates : MonoBehaviour
{
    public HasCharacterSprites hcs;
    public BasicMovement bm;

    public enum SuperState 
    {
        ALIVE = 0, GHOST
    }
    public SuperState state = SuperState.ALIVE;

    public void Awake()
    {
        hcs = GetComponentInChildren<HasCharacterSprites>();
        bm = GetComponent<BasicMovement>();
    }

    private void Start()
    {
        toggleState(SuperState.ALIVE);
    }

    public void toggleState()
    {
        toggleState((state == SuperState.ALIVE) ? SuperState.GHOST : SuperState.ALIVE);
    }

    public void toggleState(SuperState state)
    {
        this.state = state;
        if (hcs != null)
        {
            hcs.updateCharacterSpriteBasedOnState(state);
            bm.updatePhysicsBasedOnState(state);
        }
    }

    public SuperState getSuperState()
    {
        return state;
    }
}
