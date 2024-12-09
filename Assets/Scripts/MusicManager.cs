using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public enum MusicTrack
    {
        THEME, LEVEL_A, LEVEL_B, LEVEL_C, LEVEL_D, INTRO, CUTSCENE_EMPTY, VICTORY, DIALOGUE, OUTRO
    }

    public static bool toggleMusic = true;

    private static MusicManager instance;
    public static MusicTrack track = MusicTrack.THEME;
    public static float fadeVol = 1f;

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
            instance.audioSource.pitch = 1f;
            PlayTrack(track);
        }
        fadeVol = 1f;
        refreshMusic();

    }

    private static void refreshMusic()
    {
        if (SceneManager.GetActiveScene().name == "MainMenu" || SceneManager.GetActiveScene().name == "LevelSelect")
        {
            setTrack(MusicTrack.THEME);
        }
        else if (   SceneManager.GetActiveScene().name == "Level1" 
                 || SceneManager.GetActiveScene().name == "Level2")
        {
            setTrack(MusicTrack.LEVEL_A);
        }
        else if (   SceneManager.GetActiveScene().name == "Level4"
                 || SceneManager.GetActiveScene().name == "Level3"
                 || SceneManager.GetActiveScene().name == "Level5"
                 || SceneManager.GetActiveScene().name == "Level6")
        {
            setTrack(MusicTrack.LEVEL_C);
        }
        else if (   SceneManager.GetActiveScene().name == "Level7"
                 || SceneManager.GetActiveScene().name == "Level8"
                 || SceneManager.GetActiveScene().name == "Level9")
        {
            setTrack(MusicTrack.LEVEL_D);
        }
        else if (   SceneManager.GetActiveScene().name == "Level10"
                 || SceneManager.GetActiveScene().name == "Level11"
                 || SceneManager.GetActiveScene().name == "Level12"
                 || SceneManager.GetActiveScene().name == "Level13"
                 || SceneManager.GetActiveScene().name == "Bonus")
        {
            setTrack(MusicTrack.THEME);
        }
        else if (   SceneManager.GetActiveScene().name == "Dialogue1"
                 || SceneManager.GetActiveScene().name == "Dialogue2"
                 || SceneManager.GetActiveScene().name == "Dialogue3"
                 || SceneManager.GetActiveScene().name == "Dialogue4")
        {
            setTrack(MusicTrack.DIALOGUE);
        }
        else if (   SceneManager.GetActiveScene().name == "Finale" 
                 || SceneManager.GetActiveScene().name == "Credits")
        {
            setTrack(MusicTrack.OUTRO);
        }
        else if (SceneManager.GetActiveScene().name == "Cutscene")
        {
            setTrack(MusicTrack.INTRO);
        }
        else
        {
            setTrack(MusicTrack.CUTSCENE_EMPTY);
        }
    }

    private static void setTrack(MusicTrack mt)
    {
        if (track != mt)
        {
            track = mt;
            PlayTrack(track);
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

        audioSource.volume = 0.5f * fadeVol;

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
        if (audioSource.volume > 0.5f)
        {
            audioSource.volume = 0.5f;
        }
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
            case MusicTrack.THEME: return "New_Music_Theme";
            case MusicTrack.VICTORY: return "Music_Menu_Select";
            case MusicTrack.LEVEL_A: return "New_Music_Level_A2";
            case MusicTrack.LEVEL_B: return "New_Music_Level_B2";
            case MusicTrack.LEVEL_C: return "New_Music_Level_C2";
            case MusicTrack.LEVEL_D: return "New_Music_Level_D";
            case MusicTrack.CUTSCENE_EMPTY: return "New_Music_Cutscene";
            case MusicTrack.INTRO: return "New_Music_Intro";
            case MusicTrack.DIALOGUE: return "New_Music_Dialogue";
            case MusicTrack.OUTRO: return "New_Music_Outro";
            default: return "";
        }
    }

    public static void ToggleMusic(bool turnOff)
    {
        toggleMusic = !turnOff;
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
