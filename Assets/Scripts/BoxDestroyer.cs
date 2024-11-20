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
            StartCoroutine(DestroyBox());
        }
    }

    IEnumerator DestroyBox()
    {
        Debug.Log("Box destroyed!");
        destroyed = true;
        yield return new WaitForSeconds(0.5f);
        // there should be like an animation here eventually lol
        Destroy(gameObject);
    }
}
