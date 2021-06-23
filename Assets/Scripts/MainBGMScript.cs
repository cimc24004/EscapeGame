using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum AudioMode
{
    Init,
    BossMode
}
public class MainBGMScript : MonoBehaviour
{
    public GameObject MainBGM;
    AudioSource audioSource;


    AudioMode audio_mode;
    public AudioClip audio_init;
    public AudioClip audio_twice;

    private bool once = false;
    private bool once_2 = false;

    float audio_volume;
    // Start is called before the first frame update
    void Start()
    {
        audio_volume = 0.5f;

    }

    // Update is called once per frame
    void Update()
    {
        if (!once)
        {
            once = true;
        }
        if (!once_2)
        {
            once_2 = true;
        }
    }

    public void AudioChangeAndPlay(AudioMode audioMode)
    {
        audioSource = MainBGM.GetComponent<AudioSource>();

        if (audioMode == AudioMode.Init)
        {
            Debug.Log(audio_init);
            Debug.Log(audioSource);
            audioSource.clip = audio_init;
            audioSource.volume = 1;
            audioSource.Play();
        }else if(audioMode == AudioMode.BossMode)
        {
            audioSource.clip = audio_twice;
            audioSource.volume = audio_volume;
            audioSource.Play();
        }
    }



}
