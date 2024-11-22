using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostBlockOpacity : MonoBehaviour
{
    bool alive = true;
    SpriteRenderer sr;
    Color myColor = Color.white;

    void Start()
    {
        EventBus.Subscribe<AliveEvent>(FlipAlive);
        EventBus.Subscribe<DeadEvent>(FlipDead);
        sr = GetComponent<SpriteRenderer>();
        if (sr == null )
        {
            Debug.Log("Opacity cannot change without a sprite renderer");
        }
    }

    void FlipAlive(AliveEvent e)
    {
        alive = true;
    }

    void FlipDead(DeadEvent e)
    {
        if (alive)
        {
            alive = false;
            StartCoroutine(Anim());
        }
    }

    IEnumerator Anim()
    {
        //Debug.Log("ANIM STARTED");
        float elapsedTime = 0;
        float targetTime = 1.5f;
        float opacityLevel = 1;
        bool rising = false;
        bool firstLoop = true;
        float opacityAdjust = 1.25f;
        float opacityAdd = .2f;
        float opacityPower = 2;
        float y = 0;
        while (true)
        {
            elapsedTime += Time.deltaTime;
            float a = -targetTime;
            float b = targetTime;

            if (alive)
            {
                elapsedTime = -Mathf.Abs(elapsedTime);

                // Calculate the derivative with respect to elapsedTime
                float h = 0.0001f; // Small increment for numerical differentiation
                float numerator_h = (elapsedTime + h - a) * (elapsedTime + h - b) * (Mathf.Pow(elapsedTime + h, 2) - (a + b) * (elapsedTime + h) + a * b);
                float denominator_h = Mathf.Pow(a + b, 2) / 4;
                denominator_h = a * b - denominator_h;
                denominator_h = Mathf.Pow(b - a, 2) * denominator_h;
                float y_h = 4 * numerator_h / denominator_h;
                y_h = Mathf.Pow(y_h, opacityPower);
                y_h /= opacityAdjust;
                y_h += opacityAdd;

                // Calculate the slope of the tangent line (dy/dx) using the difference quotient
                float dy_dx = (y_h - y) / h;

                StartCoroutine(BackToStart(elapsedTime, y_h, dy_dx));

                break;
            }

            // BLAH BLAH BLAH calculations - Ask Luke if need be

            float numerator = (elapsedTime - a) * (elapsedTime - b) * (Mathf.Pow(elapsedTime, 2) - (a + b) * elapsedTime + a * b);
            float denominator = Mathf.Pow(a + b, 2) / 4;
            denominator = a * b - denominator;
            denominator = Mathf.Pow(b - a, 2) * denominator;
            y = 4 * numerator / denominator;
            y = Mathf.Pow(y, opacityPower);
            y /= opacityAdjust;
            y += opacityAdd;
            opacityLevel = y;
            if (elapsedTime > 0)
            {
                if (elapsedTime < .1f && rising)
                {
                    opacityLevel = .5f;
                }
                else if (rising)
                {
                    rising = false;
                    elapsedTime = 0;
                }
            }
            if (elapsedTime > targetTime)
            {
                if (firstLoop)
                {
                    firstLoop = false;
                    opacityAdjust = 3.3333f;
                    opacityPower = 6;
                    targetTime = 2.5f;
                }
                elapsedTime = -targetTime;
                rising = true;
            }
            myColor.a = opacityLevel;
            sr.color = myColor;
            yield return null;
        }
    }

    IEnumerator BackToStart(float x, float y, float slope)
    {
        float elapsedTime = 0;
        if (x < 0)
        {
            x = Mathf.Abs(x);
        }

        while (elapsedTime < x)
        {
            elapsedTime += Time.deltaTime;
            float opacity = Mathf.SmoothStep(y, 1, elapsedTime/ x);
            //Debug.Log(opacity);
            myColor.a = opacity;
            sr.color = myColor;
            yield return null;
        }
    }
}
