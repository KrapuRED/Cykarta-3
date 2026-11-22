using System;
using UnityEngine;
using MoreMountains.Tools;

public class AudioPlayerHelper : MonoBehaviour
{
    [Header("Sound Effect and ambient")]
    [SerializeField] private AudioClip audioClip;  
    [SerializeField] private float volumeAudio;  
    [SerializeField] private bool autoPlayAudio;
    
    private int _soundID;

    private void Start()
    {
        if (autoPlayAudio)
            StartAudioPlayer();
    }

    public void StartAudioPlayer()
    {
        _soundID = GetInstanceID();
        
        MMSoundManagerSoundPlayEvent.Trigger(
            audioClip,
            MMSoundManager.MMSoundManagerTracks.Sfx,
            transform.position,
            loop: true,
            volume: volumeAudio,
            ID: _soundID);
    }
}
