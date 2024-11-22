using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TetherSettings : MonoBehaviour
{
    static int frameLastTriggered;

    public float tetherRadius = 10f;
    Transform tetherVisualizer;
    public Vector3 pos;
    SpriteRenderer sr;
    public bool visualizeTether = true;
    Coroutine scaling;

    bool isScaling;

    // Start is called before the first frame update
    void Start()
    {
        pos = transform.position;
        isScaling = false;

        foreach (Transform child in transform)
        {
            if (child.tag == "TetherVisualizer")
            {
                tetherVisualizer = child;
                sr = tetherVisualizer.GetComponent<SpriteRenderer>();
                tetherVisualizer.gameObject.SetActive(false);
                //tetherVisualizer.transform.localScale = new Vector3(tetherRadius * 2, tetherRadius * 2, tetherRadius * 2);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        pos = transform.position;
        if (GameObject.FindWithTag("Player").GetComponent<HasSuperStates>().getSuperState() == HasSuperStates.SuperState.ALIVE)
        {
            HardStopCircle();
        }

        if (GameObject.FindWithTag("Player").GetComponent<JumpIntoBox>().getBoxTetherSettings() != null)
        {
            if (GameObject.FindWithTag("Player").GetComponent<JumpIntoBox>().getBoxTetherSettings().pos != transform.position)
            {
                HardStopCircle();
            }
        }
    }

    public void HardStopCircle()
    {
        if (scaling != null)
        {
            //Debug.Log("Hard stopping circle!");
            StopCoroutine(scaling);
            isScaling = false;
        }
        HideCircle();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, tetherRadius);
    }

    public void ShowCircle()
    {
        if (visualizeTether)
        {
            scaling = StartCoroutine(ScaleOverTime(new Vector3(tetherRadius * 2, tetherRadius * 2, tetherRadius * 2), true));
        }
    }

    public void HideCircle()
    {
        if (visualizeTether)
        {
            frameLastTriggered = Time.frameCount;
            StartCoroutine(ScaleOverTime(new Vector3(0.5f, 0.5f, 0.5f), false));
        }
    }

    IEnumerator ScaleOverTime(Vector3 targetScale, bool setActive)
    {
        if (!isScaling)
        {
            if (setActive)
            {
                tetherVisualizer.gameObject.SetActive(true);
            }
            isScaling = true;
            float elapsedTime = 0f;
            float duration = 1.5f;
            if (!setActive)
            {
                duration = 0.5f;
            }

            Vector3 startScaleSize = tetherVisualizer.localScale;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                tetherVisualizer.localScale = Vector3.Lerp(startScaleSize, targetScale, elapsedTime / duration);
                yield return null;
            }

            isScaling = false;

            if(!setActive)
            {
                tetherVisualizer.gameObject.SetActive(false);
            }
        }
    }
}