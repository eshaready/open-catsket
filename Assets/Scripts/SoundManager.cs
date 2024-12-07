using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public enum SoundType
    {
        WALK, WALK_GROUND, WALK_CARDBOARD, WALK_METAL, CAT_A, CAT_B, JUMP, JUMP_LAND, BOX_ENTER, BOX_LEAVE, KEY, BUTTON, DEAD,
        BOX_GRAB, BOX_THROW, CLICK, BOX_DESTROY, LASER_OFF, DOOR, TEXT_YOU, TEXT_THEM
    }

    public static bool toggleSFX = true;
    public static bool toggleMusic = true;
    private static SoundManager instance;

    private Dictionary<SoundType, AudioClip[]> soundDictionary;
    private AudioSource audioSource;
    private HasSuperStates hasSuperStates;
    private AudioChorusFilter chorusFilter;

    private HashSet<SoundType> currentlyPlayingSounds = new HashSet<SoundType>();

    public static void Initialize()
    {
        if (instance == null)
        {
            GameObject existingMusicManager = GameObject.Find("SoundManager");
            if (existingMusicManager != null)
            {
                Destroy(existingMusicManager);
            }

            GameObject soundManagerObject = new GameObject("SoundManager");
            instance = soundManagerObject.AddComponent<SoundManager>();
            DontDestroyOnLoad(soundManagerObject);
            instance.InitializeSounds();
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

    private void InitializeSounds()
    {
        soundDictionary = new Dictionary<SoundType, AudioClip[]>();
        audioSource = gameObject.AddComponent<AudioSource>();
        if (audioSource.volume > 0.8f)
        {
            audioSource.volume = 0.8f;
        }
        audioSource.volume = 0.8f;

        chorusFilter = gameObject.AddComponent<AudioChorusFilter>();
        chorusFilter.depth = 0.1f;
        chorusFilter.enabled = false;

        foreach (SoundType soundType in System.Enum.GetValues(typeof(SoundType)))
        {
            string soundName = GetSoundName(soundType);
            AudioClip[] clips = LoadAudioClips(soundName);

            if (clips.Length > 0)
            {
                soundDictionary[soundType] = clips;
            }
            else
            {
                Debug.LogWarning("No sound: " + soundName);
            }
        }

        EventBus.Subscribe<JumpEvent>(OnJumpEvent);
        EventBus.Subscribe<RunEvent>(OnRunEvent);
        EventBus.Subscribe<GroundedEvent>(OnGroundedEvent);
        EventBus.Subscribe<FreeCamMoveEvent>(OnFreeCamMoveEvent);
        EventBus.Subscribe<FreeCamEvent>(OnFreeCamEvent);
        EventBus.Subscribe<EnterBoxEvent>(OnBoxEnterEvent);
        EventBus.Subscribe<LevelCompleteEvent>(OnLevelCompleteEvent);
        EventBus.Subscribe<TrueDeadEvent>(OnTrueDeadEvent);
        EventBus.Subscribe<ButtonEnterEvent>(OnButtonEnterEvent);
        EventBus.Subscribe<BoxGrabEvent>(OnBoxGrabEvent);
        EventBus.Subscribe<BoxThrowEvent>(OnBoxThrowEvent);
        EventBus.Subscribe<BoxDestroyEvent>(OnBoxDestroyEvent);
        EventBus.Subscribe<ClickEvent>(OnClickEvent);
        EventBus.Subscribe<LaserOnEvent>(OnLaserOnEvent);
        EventBus.Subscribe<LaserOffEvent>(OnLaserOffEvent);
        EventBus.Subscribe<KeyEvent>(OnKeyEvent);
        EventBus.Subscribe<OpenDoorEvent>(OnOpenDoorEvent);
        EventBus.Subscribe<TextEventYou>(OnTextEventYou);
        EventBus.Subscribe<TextEventThem>(OnTextEventThem);
    }


    private AudioClip[] LoadAudioClips(string baseName)
    {
        //"Jump_Sound_1", "Jump_Sound_2"
        List<AudioClip> clips = new List<AudioClip>();
        /*int index = 1;

        while (true)
        {
            AudioClip clip = Resources.Load<AudioClip>(baseName);
            if (clip == null) break;
            clips.Add(clip);
            index++;
        }*/

        AudioClip clip = Resources.Load<AudioClip>(baseName);
        clips.Add(clip);

        return clips.ToArray();
    }

    public static string GetSoundName(SoundType st)
    {
        switch (st)
        {
            case SoundType.WALK_GROUND: 
                return "Walk_Ground";
            case SoundType.WALK_CARDBOARD: 
                return "Walk_Cardboard";
            case SoundType.WALK_METAL: 
                return "Walk_Metal";
            case SoundType.WALK:
                return "Walk_Normal";
            case SoundType.CAT_A: 
                return "Cat1";
            case SoundType.CAT_B: 
                return "Cat2";
            case SoundType.JUMP: 
                return "Walk_Metal";
            case SoundType.DOOR:
                return "Door";
            case SoundType.JUMP_LAND:
                return "Land";
            case SoundType.BOX_ENTER:
                return "Box_Enter";
            case SoundType.BOX_LEAVE:
                return "Box_Leave";
            case SoundType.DEAD:
                return "Laser";
            case SoundType.KEY:
                return "Key_Grab";
            case SoundType.BUTTON:
                return "Button";
            case SoundType.BOX_GRAB:
                return "Box_Impact";
            case SoundType.CLICK:
                return "Click";
            case SoundType.BOX_THROW:
                return "Crinkle";
            case SoundType.BOX_DESTROY:
                return "Box_Destroy";
            case SoundType.LASER_OFF:
                return "Laser_Return";
            case SoundType.TEXT_YOU:
                return "Text_1";
            case SoundType.TEXT_THEM:
                return "Text_2";
            default: return "";


        }
    }

    public void PlaySound(SoundType st)
    {
        if (!toggleSFX || instance == null || instance.currentlyPlayingSounds.Contains(st))
        {
            return;
        }

        //audioSource.volume = 0.8f * MusicManager.fadeVol;

        if (instance.soundDictionary.TryGetValue(st, out AudioClip[] audioClips))
        {
            int randomIndex = Random.Range(0, audioClips.Length);

            instance.audioSource.PlayOneShot(audioClips[randomIndex]);

            instance.currentlyPlayingSounds.Add(st);
            instance.StartCoroutine(RemoveSoundAfterDelay(st, audioClips[randomIndex].length));
        }
        else
        {
            Debug.LogWarning("No sound: " + st);
        }
    }

    private IEnumerator RemoveSoundAfterDelay(SoundType st, float delay)
    {
        yield return new WaitForSeconds(delay);
        currentlyPlayingSounds.Remove(st);
    }

    public static void ToggleSounds(bool turnOff)
    {
        toggleSFX = !turnOff;
    }

    private void OnJumpEvent(JumpEvent jumpEvent)
    {
        instance.PlaySound(SoundType.WALK_CARDBOARD);
    }
    private void OnRunEvent(RunEvent runEvent)
    {
        if (hasSuperStates.state != HasSuperStates.SuperState.GHOST)
        {
            instance.PlaySound(SoundType.WALK);
        }
    }

    private void OnGroundedEvent(GroundedEvent groundedEvent)
    {
        if (hasSuperStates.state != HasSuperStates.SuperState.GHOST)
        {
            instance.PlaySound(SoundType.JUMP_LAND);
        }
    }
    private void OnBoxEnterEvent(EnterBoxEvent enterBoxEvent)
    {
        if (hasSuperStates.state != HasSuperStates.SuperState.GHOST)
        {
            instance.PlaySound(SoundType.BOX_ENTER);
        }
        else
        {
            instance.PlaySound(SoundType.BOX_LEAVE);
        }
    }

    private void OnLevelCompleteEvent(LevelCompleteEvent levelCompleteEvent)
    {
        instance.PlaySound(SoundType.DOOR);
    }

    private void OnButtonEnterEvent(ButtonEnterEvent e)
    {
        instance.PlaySound(SoundType.BUTTON);
    }
    private void OnTrueDeadEvent(TrueDeadEvent e)
    {
        instance.PlaySound(SoundType.DEAD);
        instance.PlaySound(SoundType.CAT_B);
    }
    private void OnKeyEvent(KeyEvent e)
    {
        instance.PlaySound(SoundType.KEY);
    }
    private void OnFreeCamMoveEvent(FreeCamMoveEvent e)
    {
        instance.PlaySound(SoundType.WALK_GROUND);
    }
    private void OnFreeCamEvent(FreeCamEvent e)
    {
        instance.PlaySound(SoundType.CLICK);
    }
    private void OnBoxGrabEvent(BoxGrabEvent e)
    {
        instance.PlaySound(SoundType.BOX_GRAB);
    }
    private void OnBoxThrowEvent(BoxThrowEvent e)
    {

    }
    private void OnBoxDestroyEvent(BoxDestroyEvent e)
    {
        instance.PlaySound(SoundType.BOX_DESTROY);
    }
    private void OnClickEvent(ClickEvent e)
    {
        instance.PlaySound(SoundType.CLICK);
    }
    private void OnLaserOnEvent(LaserOnEvent e)
    {
        instance.PlaySound(SoundType.DEAD);
    }
    private void OnLaserOffEvent(LaserOffEvent e)
    {
        instance.PlaySound(SoundType.LASER_OFF);
    }
    private void OnOpenDoorEvent(OpenDoorEvent e)
    {
        instance.PlaySound(SoundType.CAT_A);
    }
    private void OnTextEventYou(TextEventYou e)
    {
        instance.PlaySound(SoundType.TEXT_YOU);
    }
    private void OnTextEventThem(TextEventThem e)
    {
        instance.PlaySound(SoundType.TEXT_THEM);
    }
}
