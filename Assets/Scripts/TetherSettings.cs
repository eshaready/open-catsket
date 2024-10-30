using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TetherSettings : MonoBehaviour
{
    public float tetherRadius = 10f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, tetherRadius);
    }
}
