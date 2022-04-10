using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventSoundBoss : MonoBehaviour
{
    public AudioClip audio_1;
    public AudioClip audio_2;
    AudioSource audio_source;
    // Start is called before the first frame update
    void Start()
    {
        audio_source = GetComponent<AudioSource>();
        StartCoroutine(audioPlay());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator audioPlay()
    {
        yield return new WaitForSeconds(1f);
        audio_source.clip = audio_1;
        audio_source.Play();
        yield return new WaitForSeconds(1.5f);
        audio_source.clip = audio_2;
        audio_source.Play();
        yield return new WaitForSeconds(0.8f);
        audio_source.Play();
    }
}
