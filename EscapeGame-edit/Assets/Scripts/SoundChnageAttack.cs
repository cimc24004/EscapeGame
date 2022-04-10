using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum AttackMode
{
    AttackNone,
    AttackHit
}

public class SoundChnageAttack : MonoBehaviour
{
    public AudioClip AttackNone;
    public AudioClip AttackHit;
    AudioSource audioSource;
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AudioPlay(AttackMode attack_mode)
    {
        if (attack_mode == AttackMode.AttackNone)
        {
            audioSource.clip = AttackNone;
            audioSource.Play();
        }
        else if(attack_mode == AttackMode.AttackHit)
        {
            audioSource.clip = AttackHit;
            audioSource.Play();
        }
    }


}
