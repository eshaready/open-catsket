using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TetherToBox : MonoBehaviour
{
    HasSuperStates hss;
    HasSuperStates.SuperState state;
    JumpIntoBox jib;

    Vector3 tetherPosition;
    float tetherRadius;
    // Start is called before the first frame update
    void Start()
    {
        hss = GetComponent<HasSuperStates>();
        state = hss.getSuperState();
        jib = GetComponent<JumpIntoBox>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        state = hss.getSuperState();
        if (state == HasSuperStates.SuperState.GHOST)
        {
            // tether to nearest box
            tetherPosition = jib.getBoxTetherSettings().pos;
            tetherRadius = jib.getBoxTetherSettings().tetherRadius;
            Vector3 offset = transform.position - tetherPosition;
            transform.position = tetherPosition + Vector3.ClampMagnitude(offset, tetherRadius);
            //Debug.Log("tether length: " + Vector3.Distance(transform.position, tetherPosition) + " how long it should be: " + tetherRadius + " boxpos: " + tetherPosition + " catpos: " + transform.position);
        }

    }
}

