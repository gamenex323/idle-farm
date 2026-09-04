using System;
using System.Collections.Generic;
using System.Linq;
using Lofelt.NiceVibrations;
using UnityEngine;
using UnityEngine.UI;

namespace IdleChef
{

public class SoundsHandler : SingletonBase<SoundsHandler>
{
    [SerializeField] private AudioSource bgSource, sfxSource;
    [SerializeField] private bool bg, sfx, haptic;

    [SerializeField] private Button bgButton, sfxButton, hapticButton;
    [SerializeField] private Sprite activeSprite, disableSprite;

    [SerializeField] private List<Sounds> sounds = new List<Sounds>();

    [SerializeField] private Button restoreButton;

    public bool Sfx => sfx;

    void Start()
    {
        bgButton.onClick.AddListener(OnClickMusicButton);
        sfxButton.onClick.AddListener(OnClickSFXButton);
        hapticButton.onClick.AddListener(OnClickHapticButton);
        restoreButton.onClick.AddListener(OnClickRestore);
        LoadSettings();
    }
    
    void LoadSettings()
    {
        bg = !GetSetting("BGSound");
        sfx = !GetSetting("SFXSound");
        haptic = !GetSetting("Haptics");
        
        sfxSource.gameObject.SetActive(sfx);
        bgSource.gameObject.SetActive(bg);
        
        LoadIcons();
    }

    public void PlaySfx(string name, bool playing = false)
    {
        if(playing && sfxSource.isPlaying)
            return;
        
        PlayHaptic();

        if (sfx)
        {
            sfxSource.PlayOneShot(sounds.FirstOrDefault(x => x.name == name)?.sound, 1f);
        }
    }

    public void PlayHaptic()
    {
        if (haptic)
        {
            HapticPatterns.PlayPreset(HapticPatterns.PresetType.HeavyImpact);
        }
    }
    

    bool GetSetting(string key)
    {
        return IdleChefGameData.GetBool(key);
    }

    void SetSetting(string key, bool value)
    {
        IdleChefGameData.SetBool(key, value);
    }

    public void OnClickMusicButton()
    {
        
        SetSetting("BGSound",bg);
        
        LoadSettings();
    }

    public void OnClickSFXButton()
    {
        SetSetting("SFXSound",sfx);
        
        LoadSettings();
    }

    public void OnClickHapticButton()
    {
        SetSetting("Haptics",haptic);
        
        LoadSettings();
    }

    void LoadIcons()
    {
        bgButton.image.sprite = bg ? activeSprite : disableSprite;
        sfxButton.image.sprite = sfx ? activeSprite : disableSprite;
        hapticButton.image.sprite = haptic ? activeSprite : disableSprite;
    }

    void OnClickRestore()
    {
        SetSetting("BGSound",false);
        SetSetting("SFXSound",false);
        SetSetting("Haptics",false);
        
        LoadSettings();
    }
    
    
}


[Serializable]
public class Sounds
{
    public string name;
    public AudioClip sound;
}

}