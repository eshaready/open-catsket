using UnityEngine;
using UnityEngine.Video;
using System.Collections;
using UnityEngine.SceneManagement;
using Unity.VisualScripting.Antlr3.Runtime;

public class VideoPreloader : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    private int escPressed = 0;

    void Start()
    {
        videoPlayer.prepareCompleted += OnVideoPrepared;
        videoPlayer.loopPointReached += OnVideoEnd;
        videoPlayer.Prepare();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            escPressed++;
            if(escPressed > 1)
            {
                SceneManager.LoadScene("Level1");
            }
        }
        
    }

    void OnVideoPrepared(VideoPlayer vp)
    {
        vp.prepareCompleted -= OnVideoPrepared;
        vp.Play();
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        // Load the next level when the video ends
        SceneManager.LoadScene("Level1");
    }
}