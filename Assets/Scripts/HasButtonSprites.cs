using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HasButtonSprites : MonoBehaviour
{
    public Sprite unselectedSprite;
    public Sprite selectedSprite;

    private Image i;
    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        i = GetComponent<Image>();
    }

    public void setLocked(bool selected)
    {
        if (sr != null)
        {
            i.sprite = selected ? selectedSprite : unselectedSprite;
        }

        if (i != null)
        {
            i.sprite = selected ? selectedSprite : unselectedSprite;
        }
    }
}
