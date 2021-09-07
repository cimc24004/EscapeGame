using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAudioPlay : MonoBehaviour
{
    public AudioSource audioSource;

    public float audio_play_wait_time;

    public float DistancePlayAudio;

    float play_distance;

    float audio_time;

    GameObject Player;
    // Start is called before the first frame update
    void Start()
    {
        if(audioSource == null){
            audioSource = this.gameObject.GetComponent<AudioSource>();
        }
        Player = GameObject.FindWithTag("Player");

    }

    // Update is called once per frame
    void Update()
    {
        if(Player == null){
            Player = GameObject.FindWithTag("Player");
        }

        play_distance = Vector2.Distance(Player.transform.position, this.transform.position);
        audio_time += Time.deltaTime;
        if(play_distance <= DistancePlayAudio){
            if(audio_time > audio_play_wait_time){
                audioSource.Play();
                audio_time = 0;
            }
        }    

    }

}
