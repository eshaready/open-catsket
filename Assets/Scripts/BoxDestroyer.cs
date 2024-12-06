using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxDestroyer : MonoBehaviour
{
    public bool destroyed;
    public Vector3 startPos;

    public Sprite[] boxDeathSprites;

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
            destroyed = true;
            StartCoroutine(DestroyBox());
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Enemy") && !destroyed)
        {
            destroyed = true;
            StartCoroutine(DestroyBox());
        }
    }

    IEnumerator DestroyBox()
    {
        EventBus.Publish<BoxDestroyEvent>(new BoxDestroyEvent());
        destroyed = true;
        Debug.Log("Box destroying!");
        SpriteRenderer[] childSpriteRenderers = GetComponentsInChildren<SpriteRenderer>();

        for (int i = 0; i < childSpriteRenderers.Length; i++)
        {
            childSpriteRenderers[i].enabled = false;
        }

        SpriteRenderer sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sortingLayerName = "Foreground";

        for (int i = 0; i < boxDeathSprites.Length; i++)
        {
            sr.sprite = boxDeathSprites[i];
            yield return new WaitForSeconds(0.1f);
        }

        if (GameObject.FindWithTag("Player").GetComponent<HasSuperStates>().getSuperState() == HasSuperStates.SuperState.GHOST)
        {
            Debug.Log("Was a ghost but box destroyed. Now die for real. Boxdestroyer.");
            GameObject.FindWithTag("Player").GetComponent<HitByEnemy>().DieForReal();
        }

        Debug.Log("Box now destroyed fr!");
        Destroy(gameObject);
    }
}
