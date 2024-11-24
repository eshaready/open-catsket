using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public enum MusicTrack
    {
        THEME, MENU_SELECT, LEVEL_A, LEVEL_B
    }

    public static bool toggleMusic = true;

    private static MusicManager instance;
    public static MusicTrack track = MusicTrack.LEVEL_B;

    private Dictionary<MusicTrack, AudioClip> musicDictionary;
    private AudioSource audioSource;
    private HasSuperStates hasSuperStates;
    private AudioChorusFilter chorusFilter;

    public static void Initialize()
    {
        if (instance == null)
        {
            GameObject existingMusicManager = GameObject.Find("MusicManager");
            if (existingMusicManager != null)
            {
                Destroy(existingMusicManager);
            }

            GameObject musicManagerObject = new GameObject("MusicManager");
            instance = musicManagerObject.AddComponent<MusicManager>();
            DontDestroyOnLoad(musicManagerObject);
            instance.InitializeMusic();
            PlayTrack(track);
        }

        if (SceneManager.GetActiveScene().name == "MainMenu" || SceneManager.GetActiveScene().name == "LevelSelect")
        {
            if (track != MusicTrack.THEME)
            {
                track = MusicTrack.THEME;
                PlayTrack(track);
            }
        }
        else
        {
            if (track != MusicTrack.LEVEL_B)
            {
                track = MusicTrack.LEVEL_B;
                PlayTrack(track);
            }
        }
    }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }

        GameObject catObject = GameObject.Find("Cat");
        if (catObject != null)
        {
            hasSuperStates = catObject.GetComponent<HasSuperStates>();
        }
    }

    private void Update()
    {
        if (!audioSource.isPlaying && toggleMusic)
        {
            PlayTrack(track);
        }

        if (hasSuperStates != null)
        {
            if (hasSuperStates.state == HasSuperStates.SuperState.GHOST)
            {
                audioSource.pitch = 0.75f;
                chorusFilter.enabled = true;
            }
            else
            {
                audioSource.pitch = 1f;
                chorusFilter.enabled = false;
            }
        }
        else
        {
            GameObject catObject = GameObject.Find("Cat");
            if (catObject != null)
            {
                hasSuperStates = catObject.GetComponent<HasSuperStates>();
            }
        }
    }

    private void InitializeMusic()
    {
        musicDictionary = new Dictionary<MusicTrack, AudioClip>();
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.loop = false;
        audioSource.volume = 0.5f;

        chorusFilter = gameObject.AddComponent<AudioChorusFilter>();
        chorusFilter.depth = 0.1f;
        chorusFilter.enabled = false;

        foreach (MusicTrack musicTrack in System.Enum.GetValues(typeof(MusicTrack)))
        {
            string trackName = GetTrackName(musicTrack);
            AudioClip clip = Resources.Load<AudioClip>(trackName);

            if (clip != null)
            {
                musicDictionary[musicTrack] = clip;
            }
            else
            {
                Debug.LogWarning("No music: " + trackName);
            }
        }
    }

    public static string GetTrackName(MusicTrack mt)
    {
        switch (mt)
        {
            case MusicTrack.THEME: return "Music_Theme";
            case MusicTrack.MENU_SELECT: return "Music_Menu_Select";
            case MusicTrack.LEVEL_A: return "Music_Level_A";
            case MusicTrack.LEVEL_B: return "Music_Level_B";
            default: return "";
        }
    }

    public static void ToggleMusic(bool turnOff)
    {
        if (turnOff)
        {
            PauseMusic();
        }
        else
        {
            ResumeMusic();
        }
    }

    public static void PlayTrack(MusicTrack mt)
    {
        if (!toggleMusic || instance == null) return;

        if (instance.musicDictionary.TryGetValue(mt, out AudioClip newTrack))
        {
            if (instance.audioSource.isPlaying)
            {
                instance.audioSource.Stop();
            }

            instance.audioSource.clip = newTrack;
            instance.audioSource.Play();
        }
        else
        {
            Debug.LogWarning("No music: " + mt);
        }
    }

    public static void StopMusic()
    {
        if (instance != null && instance.audioSource.isPlaying)
        {
            instance.audioSource.Stop();
        }
    }

    public static void PauseMusic()
    {
        if (instance != null && instance.audioSource.isPlaying)
        {
            instance.audioSource.Pause();
        }
    }

    public static void ResumeMusic()
    {
        if (instance != null && !instance.audioSource.isPlaying)
        {
            instance.audioSource.UnPause();
        }
    }
}
