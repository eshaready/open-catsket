using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxDestroyer : MonoBehaviour
{
    public bool destroyed;
    public Vector3 startPos;

    // Start is called before the first frame update
    void Start()
    {
        destroyed = false;
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Enemy") && !destroyed)
        {
            DestroyBox();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Enemy") && !destroyed)
        {
            DestroyBox();
        }
    }

    void DestroyBox()
    {
        Debug.Log("Box destroyed!");
        destroyed = true;
    }
}
