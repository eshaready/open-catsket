using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveCamera_vert : MonoBehaviour
{
    GameObject player;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        float vertical_pos = player.transform.position.y - 3f;
        float horizontal_pos;
        if (System.Math.Abs(player.transform.position.x - transform.position.x) < 3f)
        {
            horizontal_pos = transform.position.x;
            transform.position = new Vector3(horizontal_pos, vertical_pos, -10);
        }
        else
        {
            horizontal_pos = player.transform.position.x;
            transform.position = Vector3.Lerp(new Vector3(transform.position.x, vertical_pos, -10),
                                              new Vector3(horizontal_pos, vertical_pos, -10), 0.025f);
        }
    }
}