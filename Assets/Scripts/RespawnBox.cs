using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnBox : MonoBehaviour
{
    GameObject box;
    bool spawningBox;
    bool boxDestroyed;
    bool ghostDead;
    bool currentBox;

    public GameObject boxToSpawnPrefab;

    // Start is called before the first frame update
    void Start()
    {
        spawningBox = false;
        ghostDead = false;
        foreach (Transform child in transform)
        {
            if (child.tag == "Box")
            {
                box = child.gameObject;
                boxDestroyed = false;
            }
        }

        EventBus.Subscribe<TrueDeadEvent>(Damage);
    }

    void Damage(TrueDeadEvent e)
    {
        if (GameObject.FindWithTag("Player").GetComponent<HasSuperStates>().getSuperState() == HasSuperStates.SuperState.GHOST
            && currentBox)
        {
            StartCoroutine(WaitToCheckForBoxDeath());
        }
    }

    IEnumerator WaitToCheckForBoxDeath()
    {
        yield return new WaitForSeconds(0.2f);
        if (boxDestroyed)
        {
            Debug.Log("Was a ghost but box destroyed. Now die for real");
            GameObject.FindWithTag("Player").GetComponent<HitByEnemy>().DieForReal();
        } else
        {
            yield return new WaitForSeconds(0.2f);
            if (boxDestroyed)
            {
                Debug.Log("Was a ghost but box destroyed. Now die for real");
                GameObject.FindWithTag("Player").GetComponent<HitByEnemy>().DieForReal();
            } else
            {
                yield return new WaitForSeconds(0.2f);
                if (boxDestroyed)
                {
                    Debug.Log("Was a ghost but box destroyed. Now die for real");
                    GameObject.FindWithTag("Player").GetComponent<HitByEnemy>().DieForReal();
                } else
                {
                    yield return new WaitForSeconds(0.2f);
                    if (boxDestroyed)
                    {
                        Debug.Log("Was a ghost but box destroyed. Now die for real");
                        GameObject.FindWithTag("Player").GetComponent<HitByEnemy>().DieForReal();
                    }
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (box != null && GameObject.FindWithTag("Player").GetComponent<GhostTrailHandler>().boxPos == box.transform.position
            && GameObject.FindWithTag("Player").GetComponent<HasSuperStates>().getSuperState() == HasSuperStates.SuperState.GHOST)
        {
            currentBox = true;
        } else
        {
            currentBox = false;
        }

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
        if (!spawningBox && boxDestroyed)
        {
            yield return new WaitForSeconds(0.3f);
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
}
