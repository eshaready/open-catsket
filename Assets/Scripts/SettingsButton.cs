using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingsButton : MonoBehaviour
{
    public enum Setting
    {
        CONTINUE, RETURN, MUSIC, SFX, QUIT, START, LEVELSELECT
    }

    public Setting setting;

    public HasButtonSprites hws;
    public bool selected = false;
    public bool purchased = false;
    public int ordering = 0;

    private void Awake()
    {
        hws = GetComponent<HasButtonSprites>();
        ordering = 10;
        if (setting == Setting.MUSIC)
        {
            setMusicVol();
        }
    }

    private void Start()
    {

    }

    private void Update()
    {

    }

    public int getOrdering()
    {
        return ordering;
    }
    private void OnMouseDown()
    {
        //GlobalSounds.playSound(GlobalSounds.SoundType.BUTTON_SELECT);
        interact();
    }


    private void setMusicVol()
    {

        //GameObject mmg = GameObject.Find("MusicManager");
        //AudioSource acl = mmg.GetComponent<AudioSource>();
        //if (mmg != null)
        //{
        //acl.volume = GlobalStats.toggleMusic ? 0.333f : 0f;
        //}
    }

    public void interact()
    {
        purchased = !purchased;
        if (hws != null)
        {
            hws.setLocked(purchased);
        }
        EventBus.Publish<ClickEvent>(new ClickEvent());
        switch (setting)
        {

            case Setting.CONTINUE:
                GameObject mmg = GameObject.Find("PauseManager");
                PauseManager pm = mmg.GetComponent<PauseManager>();
                if (pm != null)
                {
                    pm.setPause(false);
                }
                break;
            case Setting.MUSIC:
                MusicManager.ToggleMusic(purchased);
                break;
            case Setting.RETURN:
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                break;
            case Setting.SFX:
                SoundManager.ToggleSounds(purchased);
                break;
            case Setting.QUIT:
                EventBus.Publish<SceneResetEvent>(new SceneResetEvent());
                SceneManager.LoadScene("MainMenu");
                break;
            case Setting.LEVELSELECT:
                EventBus.Publish<SceneResetEvent>(new SceneResetEvent());
                SceneManager.LoadScene("LevelSelect");
                break;
        }
    }
}