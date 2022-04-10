using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundBaseCreate : MonoBehaviour
{
    public GameObject SoundBase;
    public AudioClip audio_clip;
    public float SoundVolume = 1;
    AudioSource audio_source;
    public float DestroyTime = 1;
    // Start is called before the first frame update
    void Start(){
    }
    public void Create(){
        Debug.Log("Create----------------------------");
        GameObject SoundBaseObject = Instantiate(SoundBase);
        audio_source = SoundBaseObject.GetComponent<AudioSource>();
        audio_source.clip = audio_clip;
        audio_source.volume = SoundVolume;
        audio_source.Play();
        Destroy(SoundBaseObject, DestroyTime);
    }
    void Update()
    {
    }
}
