using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TetherSettings : MonoBehaviour
{
    public float tetherRadius = 10f;
    Transform tetherVisualizer;
    public Vector3 pos;
    SpriteRenderer sr;
    public bool visualizeTether = true;

    // Start is called before the first frame update
    void Start()
    {
        pos = transform.position;

        foreach (Transform child in transform)
        {
            if (child.tag == "TetherVisualizer")
            {
                tetherVisualizer = child;
                sr = tetherVisualizer.GetComponent<SpriteRenderer>();
                tetherVisualizer.gameObject.SetActive(false);
                tetherVisualizer.transform.localScale = new Vector3(tetherRadius * 2, tetherRadius * 2, tetherRadius * 2);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        pos = transform.position;
        if (GameObject.FindWithTag("Player").GetComponent<JumpIntoBox>().getBoxTetherSettings() != null)
        {
            if (GameObject.FindWithTag("Player").GetComponent<JumpIntoBox>().getBoxTetherSettings().pos != transform.position)
            {
                HideCircle();
            }
        }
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
            tetherVisualizer.gameObject.SetActive(true);
        }
    }

    public void HideCircle()
    {
        if (visualizeTether)
        {
            tetherVisualizer.gameObject.SetActive(false);
        }
    }
}