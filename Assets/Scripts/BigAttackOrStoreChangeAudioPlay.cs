using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum BigAttackOrStore
{
    BigAttack,
    Store
}

public enum StoreCharge
{
    half_until,
    last_until,
    None
}
public class BigAttackOrStoreChangeAudioPlay : MonoBehaviour
{
    public AudioClip audio_big_attack;

    public AudioClip half_until_store;
    public AudioClip last_until_store;

    AudioSource audio_source;
    // Start is called before the first frame update
    void Start()
    {
        audio_source = this.gameObject.GetComponent<AudioSource>();
    }
    public void PlayAudio(BigAttackOrStore big_attack_or_store, StoreCharge store_charge)
    {
        //audio_source.Stop();
        if (big_attack_or_store == BigAttackOrStore.BigAttack)
        {
            audio_source.loop = false;
            audio_source.clip = audio_big_attack;
            audio_source.Play();
        }
        else if (big_attack_or_store == BigAttackOrStore.Store)
        {
            if(store_charge == StoreCharge.half_until)
            {
                Debug.Log("Ç‹ÇæèIÇÌÇ¡ÇƒÇ»Ç¢Ç©ÇÁÇΩÇﬂÇƒÇÈÇ»Ç§");
                audio_source.loop = true;
                audio_source.clip = half_until_store;
                audio_source.Play();
            }
            else if(store_charge == StoreCharge.last_until)
            {
                audio_source.loop = true;
                audio_source.clip = last_until_store;
                audio_source.Play();
            }
        }
    }

    public void AudioReset()
    {
        audio_source.clip = half_until_store;
        audio_source.Stop();
        //audio_source.loop = false;
    }

}
