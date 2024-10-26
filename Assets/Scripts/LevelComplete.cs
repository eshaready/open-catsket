using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalReached : MonoBehaviour
{
    public string nextScene;
    bool reached;
    // Start is called before the first frame update
    void Start()
    {
        reached = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (reached)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                SceneManager.LoadScene(nextScene);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Player"))
        {
            EventBus.Publish<LevelCompleteEvent>(new LevelCompleteEvent(SceneManager.GetActiveScene().name, nextScene));
            reached = true;
        }
    }
}
