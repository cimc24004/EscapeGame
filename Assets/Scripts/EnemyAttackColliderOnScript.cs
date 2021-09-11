using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class EnemyAttackColliderOnScript : MonoBehaviour
{
    EnemyAnimationChange enemy_animation_change;
    public float OnColliderRange;
    GameObject Target;

    EnemyStatus enemy_status;

    ChaseToPlayer chase_to_player;

    public bool AttackOn;

    Animator anim;

    Rigidbody2D rigid;

    AttackColliderGetScript attack_collider_get;
    // Start is called before the first frame update
    void Start()
    {
        enemy_animation_change = this.gameObject.GetComponent<EnemyAnimationChange>();
        Target = GameObject.FindWithTag("Player");
        enemy_status = this.gameObject.GetComponent<EnemyStatus>();
        chase_to_player = this.gameObject.GetComponent<ChaseToPlayer>();
        foreach(GameObject g in enemy_status.AttackColliders){
            Debug.Log(g);
            g.SetActive(false);
        }
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        anim = this.gameObject.GetComponent<Animator>();
        attack_collider_get = this.gameObject.GetComponent<AttackColliderGetScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Target == null)
        {
            Target = GameObject.FindWithTag("Player");
        }
        rigid.WakeUp();
        if(enemy_status.Dead){
            enemy_animation_change.anim_status = EnemyAnimationChange.AnimationStatus.Death;
            return;
        }
        if(AttackOn){
            anim.SetTrigger("Attack");
            AttackOn = false;
        }
    }

    public void AttackGo(){
        foreach(GameObject g in enemy_status.AttackColliders){
            g.GetComponent<Toggle>().isOn = true;
        }
        AttackMiddle();
    }

    public void AttackMiddle(){
        if(attack_collider_get.AttackColliderMode){
            
        }else{

        }
    }

    public void AttackReset(){
        Debug.Log("リセット Collider");
        foreach(GameObject g in enemy_status.AttackColliders){
            // g.GetComponent<AttackColliderEvent>().OneColliderChange();
            g.GetComponent<Toggle>().isOn = false;
        }
    }
}
