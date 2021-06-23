using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioPlayScript : MonoBehaviour
{
    public bool AudioMode = true;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AudioPlay(float Time)
    {
        if(AudioMode)
        {
            this.gameObject.GetComponent<AudioSource>().Play();
            AudioMode = false;
            StartCoroutine(AudioPlayTime(Time));
        }
    }

    public void AudioPlayLoopBGM()
    {
        if (AudioMode)
        {
            this.gameObject.GetComponent<AudioSource>().Play();
            this.gameObject.GetComponent<AudioSource>().loop = true;
        }
    }

    IEnumerator AudioPlayTime(float Time)
    {
        yield return new WaitForSeconds(Time);
        AudioMode = true;
    }
}
