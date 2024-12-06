using System.Collections;
using System.Collections.Generic;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.UIElements;

public class TalkTo : MonoBehaviour
{
    public Dialogue dialogue;
    private bool nearTalk;
    // Start is called before the first frame update
    void Start()
    {
        //dialogue = GetComponent<Dialogue>();
        nearTalk = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T) && nearTalk)
        {
            dialogue.StartDialogue();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Collision with " + other.tag);
        if (other.CompareTag("Player"))
        {
           nearTalk = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            nearTalk = false;

        }

    }

}
