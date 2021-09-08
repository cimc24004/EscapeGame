using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioPlayScript : MonoBehaviour
{
    public bool AudioMode = true;
    public bool once = true;

    AudioSource audio_source;

    // Start is called before the first frame update
    void Start()
    {
        audio_source = this.gameObject.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AudioPlay(float Time)
    {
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

    

    public void AudioChangeAndPlay(AudioClip audio_clip, float time, AudioSource target_source = null){
        if(target_source == null){
            audio_source.clip = audio_clip;
            AudioPlay(time);
        }else{
            target_source.clip = audio_clip;
            AudioPlay(time);    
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
