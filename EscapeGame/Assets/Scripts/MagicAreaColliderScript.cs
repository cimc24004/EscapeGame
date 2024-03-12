using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System.Linq;
public class MagicAreaColliderScript : MonoBehaviour
{


    public GameObject TargetObject;

    Animator animator;

    SoundsController sounds_controller;

    AudioSource audio_source;

    AudioPlayScript audio_play_script;

    bool Once = false;


    // Start is called before the first frame update
    void Start()
    {
        animator = this.gameObject.GetComponent<Animator>();
        audio_source = this.gameObject.GetComponent<AudioSource>();
        audio_play_script = this.gameObject.GetComponent<AudioPlayScript>();
        sounds_controller = this.gameObject.GetComponent<SoundsController>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnEnd(){
        this.gameObject.GetComponent<BoxCollider2D>().enabled = false;
        animator.enabled = false;
        foreach(var t in TargetObject.GetComponentsInChildren<Transform>().Select((Value, Index ) => new {Value, Index})){
            SpriteRenderer sprite_re = t.Value.GetComponent<SpriteRenderer>();
            if(sprite_re != null){
                sprite_re.DOFade(0, 1).SetLink(TargetObject).SetEase(Ease.Linear);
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

}
