using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnBox : MonoBehaviour
{
    GameObject box;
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
                boxDestroyed = false;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (box != null && box.GetComponent<BoxDestroyer>() != null)
        {
            boxDestroyed = box.GetComponent<BoxDestroyer>().destroyed;
        } else
        {
            boxDestroyed = true;
            box = null;
        }

        if (boxDestroyed && !spawningBox)
        {
            StartCoroutine(SpawnNewBoxCoroutine());
        }
    }

    IEnumerator SpawnNewBoxCoroutine()
    {
        spawningBox = true;
        Debug.Log("Spawning new box...");
        GameObject spawnedBox = Instantiate(boxToSpawnPrefab, transform, false);
        boxDestroyed = false;
        box = spawnedBox;
        box.transform.localPosition = new Vector3(0, -1, 0);
        box.transform.localEulerAngles = new Vector3(0, 0, -transform.eulerAngles.z);
        yield return new WaitForSeconds(0.1f);
        spawningBox = false;
    }
}
