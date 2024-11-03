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
    void Update()
    {
        state = hss.getSuperState();
        if (state == HasSuperStates.SuperState.GHOST)
        {
            // tether to nearest box
            tetherPosition = jib.getBoxTetherSettings().pos;
            tetherRadius = jib.getBoxTetherSettings().tetherRadius;
            float dist = Vector3.Distance(tetherPosition, transform.position);
            if (dist > tetherRadius)
            {
                Vector3 fromOrigintoObject = transform.position - tetherPosition;
                fromOrigintoObject *= tetherRadius / dist;
                transform.position = tetherPosition + fromOrigintoObject;
            }
        } 
    }
}
