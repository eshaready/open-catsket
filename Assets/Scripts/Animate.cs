using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Animate : MonoBehaviour
{
    public Sprite[] sprites;
    SpriteRenderer sr;
    // Start is called before the first frame update
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        StartCoroutine(AnimateSprite());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator AnimateSprite()
    {
        int i = 0;
        while (true)
        {
            i = (i + 1) % sprites.Length;
            sr.sprite = sprites[i];
            yield return new WaitForSeconds(0.2f);
        }
    }
}
