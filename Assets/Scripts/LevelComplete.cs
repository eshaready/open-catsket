using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalReached : MonoBehaviour
{
    public string nextScene;
    public bool lockedDoor;
    bool reached;
    bool published;

    FadeScript fade;

    // Start is called before the first frame update
    void Start()
    {
        reached = false;
        published = false;
        if (GameObject.FindWithTag("Key") != null)
        {
            lockedDoor = true;
            Debug.Log("Key present in level; door locked");
        } else
        {
            lockedDoor = false;
            Debug.Log("No key present in level; door unlocked");
        }

        fade = GetComponent<FadeScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (reached)
        {
            GameObject.FindWithTag("Player").GetComponent<BasicMovement>().spaceDisabled = true;
            if (!published)
            {
                EventBus.Publish<LevelCompleteEvent>(new LevelCompleteEvent(SceneManager.GetActiveScene().name, nextScene));
                published = true;
                Debug.Log("Is pressing space disabled when the door is open?" + GameObject.FindWithTag("Player").GetComponent<BasicMovement>().spaceDisabled);
            }
            if (Input.GetKeyDown(KeyCode.Space))
            {
                StartCoroutine(OpenDoor());
            }
        }
    }

    IEnumerator OpenDoor()
    {
        EventBus.Publish<OpenDoorEvent>(new OpenDoorEvent());
        Debug.Log("Is pressing space enabled when the door is now opening?" + GameObject.FindWithTag("Player").GetComponent<BasicMovement>().spaceDisabled);
        yield return new WaitForSeconds(0.3f); // tbh edit this time to wait based on how long the door open animation takes
        StartCoroutine(FadeToScene());
        //SceneManager.LoadScene(nextScene);
    }

    IEnumerator FadeToScene()
    {
        fade.FadeIn();
        GameObject.FindWithTag("Player").GetComponent<BasicMovement>().spaceDisabled = false;

        StartCoroutine(Music());
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(nextScene);

    }

    IEnumerator Music()
    {

        float elapsedTime = 0f;
        while (elapsedTime < 1f)
        {
            if (SceneManager.GetActiveScene().name == "Level10" ||
                SceneManager.GetActiveScene().name == "Level2"  ||
                SceneManager.GetActiveScene().name == "Level6" ||
                SceneManager.GetActiveScene().name == "Dialogue1" ||
                SceneManager.GetActiveScene().name == "Dialogue2" ||
                SceneManager.GetActiveScene().name == "Dialogue3" ||
                SceneManager.GetActiveScene().name == "Level9"  || SceneManager.GetActiveScene().name == "LevelSelect" || SceneManager.GetActiveScene().name == "MainMenu")
            {
                MusicManager.fadeVol = 1f - (elapsedTime / 1f);
            }
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        MusicManager.fadeVol = 0f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Player"))
        {
            if (other.transform.GetComponent<HasSuperStates>().state == HasSuperStates.SuperState.ALIVE)
            {
                if (lockedDoor && other.transform.GetComponent<Collector>().keyCollected)
                {
                    if (!reached) {

                        EventBus.Publish<UnlockDoorEvent>(new UnlockDoorEvent());
                        EventBus.Publish<DoorOpenToTextEvent>(new DoorOpenToTextEvent());
                        reached = true;
                    }
                } else if (!lockedDoor)
                {
                    if (!reached)
                    {
                        EventBus.Publish<DoorOpenToTextEvent>(new DoorOpenToTextEvent());
                        reached = true;
                    }
                }
            }
        }
    }
}
