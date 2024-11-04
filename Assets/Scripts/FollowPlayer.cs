using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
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
        float horizontal_pos = player.transform.position.x + 5f;
        float vertical_pos;
        if (System.Math.Abs(player.transform.position.y - transform.position.y) < 3f)
        {
            vertical_pos = transform.position.y;
            transform.position = new Vector3(horizontal_pos, vertical_pos, -10);
        }
        else
        {
            vertical_pos = player.transform.position.y;
            transform.position = Vector3.Lerp(new Vector3(horizontal_pos, transform.position.y, -10),
                                              new Vector3(horizontal_pos, vertical_pos, -10), 0.025f);
        }
    }
}
