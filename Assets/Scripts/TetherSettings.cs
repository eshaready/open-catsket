using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TetherSettings : MonoBehaviour
{
    public float tetherRadius = 10f;
    public Vector3 pos;
    // Start is called before the first frame update
    void Start()
    {
        pos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        pos = transform.position;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, tetherRadius);
    }
}
