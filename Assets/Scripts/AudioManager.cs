using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource _sfx;
    [SerializeField] private AudioSource _music;
    public enum Sounds
    {
        SLAP,
        BOOM,
        CLICK,
        BOW_STRING,
        BOW_SHOOT,
    }

    public enum Musics
    {
        RESULT_SCREEN,
        BATTLE_1,
        BATTLE_2,
        MAIN_MENU,
    }
    [SerializeField] private Dictionary<Sounds, AudioClip> _audioClips;
    [SerializeField] private Dictionary<Musics, AudioClip> _musicClips;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private AudioManager Instance;
    

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        PlayMusic(Musics.MAIN_MENU);
    }

    public void PlayMusic(Musics sound)
    {
        _music.clip = _musicClips[sound];
        _music.Play();
    }
    public void PlaySound(Sounds sound)
    {
        _sfx.clip = _audioClips[sound];
        _sfx.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
