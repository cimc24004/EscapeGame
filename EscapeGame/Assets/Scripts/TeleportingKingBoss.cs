using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class TeleportingKingBoss : MonoBehaviour
{
    public float Destroyspeed;
    SpriteRenderer sprite_renderer;

    public GameObject TeleportingSoundObject;

    AudioSource audio_source;
    // Start is called before the first frame update
    void Start()
    {
        sprite_renderer = this.gameObject.GetComponent<SpriteRenderer>();
        audio_source = TeleportingSoundObject.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(this != null && sprite_renderer != null && this.gameObject != null){
            sprite_renderer.DOFade(0, Destroyspeed).SetEase(Ease.Linear).SetLink(this.gameObject).OnComplete(() => {
                Debug.Log("--------SpriteRenderDoColorChange--0---------");
                if(this.gameObject != null){
                    Destroy(this.gameObject);
                }
                sprite_renderer.DOKill();
            });
            if(TeleportingSoundObject != null){
                if(!audio_source.isPlaying){
                    audio_source.Play();
                }
            }
        }

    }

    private void OnDisable() {
        sprite_renderer.DOKill();
    }
}
