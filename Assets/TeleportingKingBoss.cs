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
        sprite_renderer.DOFade(0, Destroyspeed).OnComplete(() => {
            Destroy(this.gameObject);
        });
    }
}
