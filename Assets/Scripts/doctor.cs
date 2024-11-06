using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class doctor : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit hit1;
        RaycastHit hit2;
        
        
        
        if (Physics.Raycast(transform.position, Vector3.right, out hit1, 3))
        {
            Debug.Log("Hit right");
            Debug.DrawRay(transform.position, Vector3.right * hit1.distance, Color.red);
        }
        else if (Physics.Raycast(transform.position, Vector3.left, out hit2,3)) 
        {
            Debug.Log("Hit left");
            Debug.DrawRay(transform.position, Vector3.left* hit2.distance, Color.red);
        }
        else
        {
            Debug.DrawRay(transform.position, Vector3.left * 3, Color.white); 
            Debug.DrawRay(transform.position, Vector3.right * 3, Color.white);
            Debug.Log("Did not Hit");
        }
    }
}
