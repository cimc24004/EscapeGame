using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAnimationChange : MonoBehaviour
{
    public enum AnimationStatus {
        Walk,
        Attack,
        Stop,
        Death
    }
    public AnimationStatus anim_status;
    Animator anim;
    public GameObject AttackCollider;
    ChaseToPlayer chase_to_player;
    public bool AttackColiderFromAnimation;
    // Start is called before the first frame update
    void Start()
    {
        anim = this.gameObject.GetComponent<Animator>();
        AttackCollider.SetActive(false);
        chase_to_player = this.gameObject.GetComponent<ChaseToPlayer>();
    }

    // Update is called once per frame
    void Update()
    {
        if(anim_status != AnimationStatus.Attack)
        {
            AttackCollider.SetActive(false);
        }
        if (anim_status == AnimationStatus.Attack)
        {
            anim.SetTrigger("Attack");
            if(!AttackColiderFromAnimation){
                AttackCollider.SetActive(true);
            }
        }
        else if(anim_status == AnimationStatus.Walk)
        {
            anim.SetTrigger("Walk");

        }
        else if(anim_status == AnimationStatus.Stop && chase_to_player.StopExist)
        {
            Debug.Log("STOP!!!!!!!!");
             anim.SetTrigger("Stop");
        }else if(anim_status == AnimationStatus.Death){
            anim.SetTrigger("Death");
        }
    }
}
