using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropABox : UsesButtonOrSwitch
{
    GameObject box;
    public bool onlySpawnOnBoxDeath = true;
    bool canSpawnBox;
    bool boxDestroyed;

    public GameObject boxToSpawnPrefab;

    private void Awake()
    {
        if (onlySpawnOnBoxDeath)
        {
            foreach (Transform child in transform)
            {
                if (child.tag == "Box")
                {
                    box = child.gameObject;
                }
            }
            canSpawnBox = false;
        }
        else
        {
            canSpawnBox = true;
        }
    }

    private void Update()
    {
        boxDestroyed = box.GetComponent<BoxDestroyer>().destroyed;
    }

    protected override void OnButtonOrSwitchUsed(bool newState)
    {
        if (onlySpawnOnBoxDeath)
        {
            if (boxDestroyed && !canSpawnBox)
            {
                canSpawnBox = true;
            }
        }

        if (canSpawnBox && newState)
        {
            // instantiate a new box here
            Debug.Log("Spawning new box...");
            GameObject spawnedBox = Instantiate(boxToSpawnPrefab, transform, false);
            box = spawnedBox;
            box.transform.localPosition = new Vector3(0, -1, 0);
            box.transform.localEulerAngles = new Vector3(0, 0, -transform.eulerAngles.z);
            if (onlySpawnOnBoxDeath)
            {
                canSpawnBox = false;
                boxDestroyed = false;
            }
        }
    }
}
