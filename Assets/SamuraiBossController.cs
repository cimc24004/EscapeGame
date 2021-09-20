using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;
public class SamuraiBossController : SerializedMonoBehaviour
{
    [Button]
    public void Button1(){
        CreateSlashAttack();
    }
    SamuraiBossMoveScript samurai_boss_move;

    public float AttackColliderRange;
    public float AttackSlashCreateStartTime;

    public bool Attack;

    public GameObject Slash;

    public GameObject SlashPosition;

    public bool AttackPermit = true;

    Animator anim;

    int AttackNumber = 1;

    public AttackColliderEvent attack_collider_event;
    public AttackColliderEvent attack_collider_event_2;

    AttackColliderEvent slash_attack_collider_event;

    Toggle attack_toggle;
    Toggle attack_toggle_2;

    float EnemyFromPlayerDistance;

    float AttackStoreTimeNow;

    float AttackSlashCreateTimeNow;
    
    float AttackSlashCreateStartTimeNow;
    float AttackSlashCreateWhileTimeNow;

    public float AttackStoreWaitTime;

    public float AttackSlashCreateTime;

    public float AttackSlashCreateWhileTime;

    GameObject Player;

    public bool Attack1, Attack2;

    public bool SlashAttack;

    public bool AttackEnd = true;

    Rigidbody2D rigid;
    SoundsController sounds_controller;
    EnemyAttackColliderOnScript enemy_attack_collider_on;

    public AttackColliderSound collider_sound;

    public GameObject SlashStore;

    Toggle SlashStoreToggle;

    AudioSource collider_sound_source;

    BossStatus samurai_boss_status;

    AudioSource SlashStoreAudioSource;

    public bool TeleportGO;
    // Start is called before the first frame update
    void Start()
    {
        sounds_controller = this.gameObject.GetComponent<SoundsController>();
        samurai_boss_move = this.gameObject.GetComponent<SamuraiBossMoveScript>();
        anim = this.gameObject.GetComponent<Animator>();
        attack_toggle = attack_collider_event.GetComponent<Toggle>();
        attack_toggle_2 = attack_collider_event_2.GetComponent<Toggle>();
        Player = GameObject.FindWithTag("Player");
        collider_sound_source = collider_sound.GetComponent<AudioSource>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        SlashStoreToggle = SlashStore.GetComponent<Toggle>();
        SlashStoreAudioSource = SlashStore.GetComponent<AudioSource>();
        samurai_boss_status = this.gameObject.GetComponent<BossStatus>();
        // enemy_attack_collider_on = this.gameObject.GetComponent<EnemyAttackColliderOnScript>();
    }

    // Update is called once per frame
    void Update()
    {
        rigid.WakeUp();
        int RandomSlashAttack = Random.Range(0, 800);
        if(RandomSlashAttack == 5){
            // SlashAttack = true;
        }
        EnemyFromPlayerDistance = this.transform.position.x - Player.transform.position.x;
        if(AttackColliderRange >= Mathf.Abs(EnemyFromPlayerDistance)){
            samurai_boss_move.MoveMode = false;
            Debug.Log("------------------Range--------------");
            Attack = true;
            Debug.Log("Attack: " + Attack);
            Debug.Log("AttackEnd: " + AttackEnd);
            // enemy_attack_collider_on.AttackOn = true;
        }else{
            Debug.Log("-------------Range Out----------");
            Attack = false;
            samurai_boss_move.MoveMode = true;
            ResetAttacks();
            // enemy_attack_collider_on.AttackOn = false;
        }
        // if(samurai_boss_status.AttackedMode){
        //     ResetAttacks();
        // }
        if(SlashAttack){
            samurai_boss_move.MoveMode = false;
            SlashStoreToggle.isOn = true;
            ResetAttacks();
            AttackStoreTimeNow += Time.deltaTime;
            if(AttackStoreTimeNow < AttackStoreWaitTime){
                AttackSlashCreateStartTimeNow += Time.deltaTime;
               if(AttackSlashCreateStartTime < AttackSlashCreateStartTimeNow){
                    AttackSlashCreateWhileTimeNow += Time.deltaTime;
                    if(AttackSlashCreateWhileTimeNow < AttackSlashCreateWhileTime){
                        AttackSlashCreateTimeNow += Time.deltaTime;
                        if(AttackSlashCreateTimeNow > AttackSlashCreateTime){
                            CreateSlashAttack();
                            AttackSlashCreateTimeNow = 0;
                        }
                    }
               }
            }else{
                SlashAttack = false;
            }
            samurai_boss_move.MoveMode = false;
        }else{
            SlashStoreToggle.isOn = false;
            AttackStoreTimeNow = 0;
            AttackSlashCreateWhileTimeNow = 0;
            AttackSlashCreateTimeNow = 0;
            AttackSlashCreateStartTimeNow = 0;
            // samurai_boss_move.MoveMode = true;
        }
        if(TeleportGO){
            
        }
        anim.SetBool("AttackStore", SlashAttack);
        // if(samurai_boss_status.AttackedMode){
        //     ResetAttacks();
        // }
        if(Attack && AttackPermit && !samurai_boss_status.AttackedMode){
            if(AttackEnd && !SlashAttack){
                if(!Attack1 && !Attack2){
                    Debug.Log("--------------------1111");
                    anim.SetTrigger("Attack1");
                }else if(Attack2 == false && Attack1 == true){
                    anim.SetTrigger("Attack2");
                }
            }
            // Attack = false;
        }else{
            // ResetAttacks();
        }
            Debug.Log("Attack---2------: " + Attack);
    }

    public void AttackStart(){
        attack_toggle.isOn = false;
        attack_toggle_2.isOn = false;
        AttackEnd = false;
        Debug.Log("AttacksStartssssss---------------------");
    }

    public void Attack1Start(){
        attack_toggle.isOn = true;
        attack_toggle_2.isOn = false;
        Attack1 = true;
        Attack2 = false;
    }

    public void Attack2Start(){
        attack_toggle.isOn = false;
        attack_toggle_2.isOn = true;
        Attack2 = true;
        Attack1 = false;
    }

    public void AttacksEnd(){
        AttackEnd = true;
    }

    public void AttacksMiddle(){
        if(collider_sound.ColliderMode){
            collider_sound_source.PlayOneShot(sounds_controller.audios["AttackHit"]);
        }else{
            collider_sound_source.PlayOneShot(sounds_controller.audios["AttackNone"]);
        }
    }

    public void ResetAttacks()
    {
        Debug.Log("ResetAttacks---------------------");
        Attack1 = false;
        Attack2 = false;
        AttackEnd = true;
        attack_toggle.isOn = false;
        attack_toggle_2.isOn = false;
    }

    public void CreateSlashAttack(){
        GameObject SlashObject = Instantiate(Slash, SlashPosition.transform.position, Quaternion.identity);
        slash_attack_collider_event = SlashObject.GetComponent<AttackColliderEvent>();
        slash_attack_collider_event.Attack = samurai_boss_status.Attack * 2;
        slash_attack_collider_event.KnockPower = samurai_boss_status.KnockPower;
        slash_attack_collider_event.EnemyObject = this.gameObject;
        slash_attack_collider_event.MyParent = this.gameObject;
    }

    public void IsOnAudioPlay(bool ison){
        if(ison == true){
            SlashStoreAudioSource.Play();
        }
    }
}
