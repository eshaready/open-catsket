using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FlickerText : MonoBehaviour
{
    TMP_Text text;
    public float min_opacity = 0.6f;
    public float max_opacity = 0.9f;
    // Start is called before the first frame update
    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        StartCoroutine(FlickerOpacity());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator FlickerOpacity()
    {
        while (true)
        {
            text.color = new Color(1f, 1f, 1f, max_opacity);
            yield return new WaitForSeconds(0.4f);
            text.color = new Color(1f, 1f, 1f, min_opacity);
        }
    }
}
