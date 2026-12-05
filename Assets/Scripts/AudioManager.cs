using System;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Serializable]
    private class SoundClip
    {
        public Sounds key;
        public AudioClip value;
    }

    [Serializable]
    private class MusicClip
    {
        public Musics key;
        public AudioClip value;
    }

    [SerializeField] private AudioSource _sfx;
    [SerializeField] private AudioSource _music;
    [SerializeField] private List<SoundClip> _audioClips = new List<SoundClip>();
    [SerializeField] private List<MusicClip> _musicClips = new List<MusicClip>();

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

    public static AudioManager Instance { get; private set; }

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

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void PlayMusic(Musics music)
    {
        if (_music == null)
        {
            Debug.LogError("AudioManager has no music AudioSource.", this);
            return;
        }

        var clip = FindMusicClip(music);
        if (clip == null)
        {
            Debug.LogError($"AudioManager has no music clip assigned for {music}.", this);
            return;
        }

        if (_music.clip == clip && _music.isPlaying)
            return;

        _music.clip = clip;
        _music.loop = true;
        _music.Play();
    }

    public void PlaySound(Sounds sound)
    {
        if (_sfx == null)
        {
            Debug.LogError("AudioManager has no SFX AudioSource.", this);
            return;
        }

        var clip = FindSoundClip(sound);
        if (clip == null)
        {
            Debug.LogError($"AudioManager has no sound clip assigned for {sound}.", this);
            return;
        }

        _sfx.PlayOneShot(clip);
    }

    private AudioClip FindSoundClip(Sounds sound)
    {
        if (_audioClips == null)
            return null;

        foreach (var clip in _audioClips)
        {
            if (clip != null && clip.key == sound)
                return clip.value;
        }

        return null;
    }

    private AudioClip FindMusicClip(Musics music)
    {
        if (_musicClips == null)
            return null;

        foreach (var clip in _musicClips)
        {
            if (clip != null && clip.key == music)
                return clip.value;
        }

        return null;
    }
}
