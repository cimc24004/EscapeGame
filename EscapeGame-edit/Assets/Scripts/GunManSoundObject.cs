using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunManSoundObject : MonoBehaviour
{
    public AudioClip audio_fire;
    public AudioClip audio_having;
    AudioSource audio_source;

    public GameObject Sound;
    // Start is called before the first frame update
    void Start()
    {
        audio_source = Sound.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AudioHavingGun()
    {
        audio_source.clip = audio_having;
        audio_source.Play();
    }
    public void AudioFireGun()
    {
        audio_source.clip = audio_fire;
        audio_source.Play();
    }
}
