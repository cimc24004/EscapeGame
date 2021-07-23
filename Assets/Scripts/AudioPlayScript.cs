using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioPlayScript : MonoBehaviour
{
    public bool AudioMode = true;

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
        if(AudioMode)
        {
            audio_source.Play();
            AudioMode = false;
            StartCoroutine(AudioPlayTime(Time));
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
}
