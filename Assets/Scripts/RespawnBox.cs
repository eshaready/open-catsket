using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnBox : MonoBehaviour
{
    GameObject box;
    bool canSpawnBox;
    bool spawningBox;
    bool boxDestroyed;

    public GameObject boxToSpawnPrefab;

    // Start is called before the first frame update
    void Start()
    {
        spawningBox = false;
        foreach (Transform child in transform)
        {
            if (child.tag == "Box")
            {
                box = child.gameObject;
                canSpawnBox = false;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        boxDestroyed = box.GetComponent<BoxDestroyer>().destroyed;
        if (boxDestroyed && !canSpawnBox & !spawningBox)
        {
            canSpawnBox = true;
            SpawnNewBox();
        }
    }

    void SpawnNewBox()
    {
        Debug.Log("Spawning new box...");
        spawningBox = true;
        GameObject spawnedBox = Instantiate(boxToSpawnPrefab, transform, false);
        boxDestroyed = false;
        box = spawnedBox;
        box.transform.localPosition = new Vector3(0, -1, 0);
        box.transform.localEulerAngles = new Vector3(0, 0, -transform.eulerAngles.z);
        canSpawnBox = false;
        spawningBox = false;
    }
}
