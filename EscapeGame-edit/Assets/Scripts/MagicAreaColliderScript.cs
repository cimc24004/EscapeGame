using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System.Linq;
public class MagicAreaColliderScript : MonoBehaviour
{
    GameObject Player;

    bool Collider;
    PlayerStatus player_status;

    public GameObject TargetObject;

    Animator animator;

    SoundsController sounds_controller;

    AudioSource audio_source;

    AudioPlayScript audio_play_script;

    bool Once = false;

    bool DestroyMine;

    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        player_status = Player.GetComponent<PlayerStatus>();
        animator = this.gameObject.GetComponent<Animator>();
        audio_source = this.gameObject.GetComponent<AudioSource>();
        audio_play_script = this.gameObject.GetComponent<AudioPlayScript>();
        sounds_controller = this.gameObject.GetComponent<SoundsController>();
    }

    // Update is called once per frame
    void Update()
    {
        // this.gameObject.transform.rotation = Quaternion.Euler(0,0,0);
        // this.gameObject.transform.Rotate(0,0,0);
        if(Collider){
        }
    }

    public void OnEnd(){
        this.gameObject.GetComponent<BoxCollider2D>().enabled = false;
        animator.enabled = false;
        foreach(var t in TargetObject.GetComponentsInChildren<Transform>().Select((Value, Index ) => new {Value, Index})){
            SpriteRenderer sprite_re = t.Value.GetComponent<SpriteRenderer>();
            if(sprite_re != null){
                sprite_re.DOFade(0, 1).SetLink(TargetObject).SetEase(Ease.Linear).OnComplete(() => {

                    Destroy(t.Value.gameObject);
                });
            }
            if(t.Index == TargetObject.GetComponentsInChildren<Transform>().Count() - 1){
                Destroy(TargetObject, 1f);
            }
        }
        // Destroy(TargetDestroyObject);
    }

    public void OnEndStart(){
        
        audio_play_script.AudioLoopSound(false);
        audio_source.Stop();
        audio_source.PlayOneShot(sounds_controller.audios["End"]);

    }

    public void OnStart(){
        audio_play_script.AudioLoopSound(false);
        audio_source.Stop();
        audio_source.PlayOneShot(sounds_controller.audios["Start"]);
    }

    public void OnNow(){
        if(!Once){
            audio_play_script.AudioLoopSound(true);
            audio_source.Stop();
            audio_play_script.AudioChangeAndPlay(sounds_controller.audios["Now"], 0);
            Once = true;
        }

    }


    private void OnTriggerStay2D(Collider2D other) {
        if(other.gameObject.tag == "Player"){
            Debug.Log("-----------------PLAYER");
            player_status.Attacked(1f, Vector2.zero);
            Collider = true;
        }
    }
}
