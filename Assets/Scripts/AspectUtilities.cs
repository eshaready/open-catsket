using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AspectUtilities : MonoBehaviour
{
    Vector2 resolution;
    private void Start()
    {
        Adjust();
        resolution = new Vector2(Screen.width, Screen.height);
    }

    private void Update()
    {
        if (resolution.x != Screen.width || resolution.y != Screen.height)
        {
            Adjust();

            resolution = new Vector2(Screen.width, Screen.height);
        }
    }


    public void Adjust()
    {
        float targetAspect = 16f / 9f;

        float windowAspect = (float)(Screen.width) / (float)Screen.height;

        float scaleHeight = windowAspect / targetAspect;

        Camera camera = Camera.main;

        Rect rect = camera.rect;


        if (scaleHeight > 1)
        {
            rect.width = 1f;
            rect.height = scaleHeight;
            rect.x = 0f;
            rect.y = (1f - scaleHeight) / 2f;
        }
        else
        {
            float scaleWidth = 1f / scaleHeight;

            rect.width = scaleWidth;
            rect.height = 1f;
            rect.x = (1f - scaleWidth) / 2f;
            rect.y = 0;
        }

        camera.rect = rect;

        Camera.main.clearFlags = CameraClearFlags.SolidColor;
        Camera.main.backgroundColor = Color.black;

        Debug.Log(rect);
    }
}
