using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class AudioManager : SerializedMonoBehaviour
{
    private static AudioManager current;
    
    public AudioSource musicSource;
    public AudioSource sfxSource;

    public SerializableDictionary<string, AudioClip> loopedAudio = 
        new SerializableDictionary<string, AudioClip>();
    
    public SerializableDictionary<string, AudioClip> sfx = 
        new SerializableDictionary<string, AudioClip>();

    private void Awake()
    {
        current = this;
    }

    public static void PlayMusic(string clipName)
    {
        current.PlayMusicNonStatic(clipName);
    }
    
    public static void PlaySound(string clipName)
    {
        current.PlaySoundNonStatic(clipName);
    }

    private void PlayMusicNonStatic(string clipName)
    {
        if(current == null) return;
        
        if (loopedAudio.ContainsKey(clipName))
        {
            musicSource.clip = loopedAudio[clipName];
            musicSource.Play();
            musicSource.loop = true;
        }
    }
    
    private void PlaySoundNonStatic(string clipName)
    {
        if(current == null) return;
        
        if (sfx.ContainsKey(clipName))
        {
            sfxSource.PlayOneShot(sfx[clipName]);
        }
    }

}
