using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class TeleportingKingBoss : MonoBehaviour
{
    public float Destroyspeed;
    SpriteRenderer sprite_renderer;
    // Start is called before the first frame update
    void Start()
    {
        sprite_renderer = this.gameObject.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if(this != null && sprite_renderer != null && this.gameObject != null){
            sprite_renderer.DOFade(0, Destroyspeed).OnComplete(() => {
                if(this.gameObject != null){
                    Destroy(this.gameObject);
                }
            });
        }

    }

    private void OnDisable() {
        sprite_renderer.DOKill();
    }
}
