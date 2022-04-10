using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class MoveToTargetWeapon : MonoBehaviour
{
    GameObject Player;
    public WeaponSwordMoveToStopExit weapon_sword_stop_exit;
    
    public float speed;

    Rigidbody2D rigid;

    Vector2 Position;

    float rad;

    Vector3 forward;
    
    public bool SwordHasDestroy;

    public float FadeOutSpeed;

    SpriteRenderer sprite_renderer;

    TransParentChildRen trans_parent_children;

    public GameObject FadeTarget;

    public LookAtTarget look_at_target;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        rigid = weapon_sword_stop_exit.gameObject.GetComponent<Rigidbody2D>();
        sprite_renderer = FadeTarget.GetComponent<SpriteRenderer>();
        trans_parent_children = this.gameObject.GetComponent<TransParentChildRen>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(!look_at_target.LookEnd){
            forward = Vector2.Scale((Player.transform.position - this.transform.position), new Vector3(1, 1, 0)).normalized;
        }
        if(SwordHasDestroy){
            sprite_renderer.DOFade(0, FadeOutSpeed).SetLink(this.gameObject).OnComplete(() => {
                sprite_renderer.DOKill();

                Destroy(this.gameObject, 0.5f);
            });
        }

        if(rigid != null && rigid.bodyType != RigidbodyType2D.Static){
            rigid.velocity = new Vector3(forward.x, forward.y, 0) * speed;
        }
    }
}
