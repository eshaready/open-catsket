using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostTrailHandler : MonoBehaviour
{
    LineRenderer lr;
    HasSuperStates hss;
    HasSuperStates.SuperState state;
    JumpIntoBox jib;
    SpriteRenderer sr;
    public Vector3 boxPos;
    float tetherRadius;
    public float farThreshold = 0.75f;
    TetherSettings currentBox;

    // Start is called before the first frame update
    void Start()
    {
        hss = GetComponent<HasSuperStates>();
        lr = GetComponent<LineRenderer>();
        jib = GetComponent<JumpIntoBox>();
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        state = hss.getSuperState();
        if (state == HasSuperStates.SuperState.GHOST && !jib.isJumping)
        {
            lr.enabled = true;
            // then we actually render the line
            boxPos = jib.getCurrentBoxPos();
            if (boxPos != Vector3.negativeInfinity)
            {
                lr.endWidth = 0.3f;
                lr.startWidth = 0.1f;
                lr.startColor = new Color(1, 1, 1, 0.2f);
                lr.endColor = new Color(1, 1, 1, 0.5f);

                // turn red as you near the edge of your rope
                currentBox = jib.getBoxTetherSettings();
                tetherRadius = currentBox.tetherRadius;
                float lineLength = Vector3.Distance(lr.GetPosition(0), lr.GetPosition(1));
                float redRatio = 1 - lineLength / tetherRadius;

                // setting color
                lr.endColor = new Color(1, redRatio, redRatio, 0.5f);
                lr.SetPosition(0, boxPos);
                lr.SetPosition(1, transform.position);

                if (lineLength >= tetherRadius * farThreshold)
                {
                    float spriteRedTint = (lineLength - tetherRadius * farThreshold) / (tetherRadius * (1 - farThreshold));
                    sr.color = new Color(1, 1 - spriteRedTint, 1 - spriteRedTint, sr.color.a);
                }
                else
                {
                    sr.color = Color.white;
                }

                // and add the tether distance visualizer
                state = hss.getSuperState();
                if (state == HasSuperStates.SuperState.GHOST && !jib.isJumping)
                {
                    jib.getBoxTetherSettings().ShowCircle();
                }

            }
        }
        else
        {
            lr.enabled = false;
            sr.color = Color.white;
            if (currentBox != null)
            {
                //Debug.Log("Hard stopping circle from ghost trail handler");
                currentBox.HardStopCircle();
            }
        }
    }
}
