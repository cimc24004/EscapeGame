using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class AudioPlayScript : MonoBehaviour
{
    public bool AudioMode = true;
    public bool once = true;


    AudioSource audio_source;

    [Range(0,1)]

    public float FadeSpeed;

    public bool FadeInMode;

    public bool FadeIN;

    SoundsController sounds_controller;
    // Start is called before the first frame update
    void Start()
    {
        sounds_controller = this.gameObject.GetComponent<SoundsController>();
        audio_source = this.gameObject.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AudioPlay(float Time)
    {
        if(audio_source != null){
            if (once)
            {
                if (AudioMode)
                {
                    audio_source.Play();
                    AudioMode = false;
                    StartCoroutine(AudioPlayTime(Time));
                }
            }
            else
            {
                StartCoroutine(AudioWaitPlayTime(Time));
            }
        }


    }

    public void VolumeChange(float volume){
        audio_source.volume = volume;
    }
    public void AudioClipAndPlayFromSoundsController(string name){
        audio_source.clip = sounds_controller.audios[name];
        audio_source.Play();
    }

    public void AudioClipSelectPlay(AudioClip audio_clip){
        audio_source.clip = audio_clip;
        audio_source.Play();
    }

    public void AudioVolumeFadeIn(float volume){
        audio_source.volume = 0;
        audio_source.DOFade(volume, 1).SetEase(Ease.Linear).SetLink(this.gameObject);
    }

    public void AudioVolumeFadeOut(float volume){
        audio_source.DOFade(volume, 0).SetEase(Ease.Linear).SetLink(this.gameObject);
    }

    public void AudioLoopSound(bool loop){
        if(loop == true){
            audio_source.loop = true;
        }else{
            audio_source.loop = false;
        }
    }

    

    public void AudioChangeAndPlay(AudioClip audio_clip, float time, AudioSource target_source = null){
        if(target_source == null){
            audio_source.clip = audio_clip;
            AudioPlay(time);
        }else{
            target_source.clip = audio_clip;
            AudioPlay(time);    
        }

    }

    public void AudioCheckPlay(bool check){
        if(check == true){
            AudioPlay(0);
        }

    }
    public void AudioPlayLoopBGM()
    {
        if (AudioMode)
        {
            audio_source.Play();
            audio_source.loop = true;
        }
    }
    public void AudioReset() {
        audio_source.Stop();
    }

    IEnumerator AudioPlayTime(float Time)
    {
        yield return new WaitForSeconds(Time);
        AudioMode = true;
    }
    IEnumerator AudioWaitPlayTime(float time)
    {
        yield return new WaitForSeconds(time);
        audio_source.Play();
    }
}
