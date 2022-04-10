using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAnimationChange : MonoBehaviour
{
    public enum AnimationStatus {
        Stop,
        Walk,
        Attack,
        Death,
        Damage
    }
    public AnimationStatus anim_status;
    Animator anim;
    public GameObject AttackCollider;
    ChaseToPlayer chase_to_player;
    public bool AttackColiderFromAnimation;

    Rigidbody2D rigid;
    // Start is called before the first frame update
    void Start()
    {
        anim = this.gameObject.GetComponent<Animator>();
        AttackCollider.SetActive(false);
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        chase_to_player = this.gameObject.GetComponent<ChaseToPlayer>();
    }

    // Update is called once per frame
    void Update()
    {
        // if(anim_status != AnimationStatus.Attack)
        // {
        //     AttackCollider.SetActive(false);
        // }
        // if (anim_status == AnimationStatus.Attack)
        // {
        //     anim.SetTrigger("Attack");
            
        //     if(!AttackColiderFromAnimation){
        //         AttackCollider.SetActive(true);
        //     }
        //     chase_to_player.WalkMode = false;
        //     chase_to_player.PermitAnimationMove = false;
        // }
        // else if(anim_status == AnimationStatus.Walk)
        // {
        //     anim.SetTrigger("Walk");
        //     chase_to_player.WalkMode = true;
        //     chase_to_player.PermitAnimationMove = true;
        // }
        // else if(anim_status == AnimationStatus.Stop && chase_to_player.StopExist)
        // {
        //      anim.SetTrigger("Stop");
        //     chase_to_player.WalkMode = false;
        //     chase_to_player.PermitAnimationMove = false;
        // }else if(anim_status == AnimationStatus.Death){
        //     anim.SetTrigger("Death");
        //     chase_to_player.WalkMode = false;
        //     chase_to_player.PermitAnimationMove = false;
        // }else if(anim_status == AnimationStatus.Damage){
        //     anim.SetTrigger("Damage");
        //     chase_to_player.WalkMode = true;
        //     chase_to_player.PermitAnimationMove = true;
        // }
    }
}
