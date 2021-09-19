using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;
public class EnemyAttackColliderOnScript : SerializedMonoBehaviour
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

    public GameObject AttackSoundObject;

    AudioSource audio_attack;

    SoundsController sounds_controller;

    AttackColliderSound attack_collider_sound_script;

    public bool RandomAttackMode;
    [ShowIf("RandomAttackMode")] public string[] AttackAnimationParametersName;

    int AttackAnimationParametersLength;
    int RandomAttack;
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
        if(AttackSoundObject != null){
            audio_attack = AttackSoundObject.GetComponent<AudioSource>();
            sounds_controller = this.gameObject.GetComponent<SoundsController>();
            attack_collider_sound_script = AttackSoundObject.GetComponent<AttackColliderSound>();
        }
        
        attack_collider_get = this.gameObject.GetComponent<AttackColliderGetScript>();
        AttackAnimationParametersLength = AttackAnimationParametersName.Length;
        RandomAttack = Random.Range(0, AttackAnimationParametersLength);
    }

    // Update is called once per frame
    void Update()
    {
        if(Target == null)
        {
            Target = GameObject.FindWithTag("Player");
        }
        if(enemy_status.Dead){
            enemy_animation_change.anim_status = EnemyAnimationChange.AnimationStatus.Death;
            return;
        }
        if(AttackOn){
            if(RandomAttackMode){
                Debug.Log("RandomAttack: " + RandomAttack);
                anim.SetTrigger(AttackAnimationParametersName[RandomAttack]);
            }else{
                anim.SetTrigger("Attack");
            }
            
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
        Debug.Log("AttackColliderMode: " + attack_collider_get.AttackColliderMode);
        if(attack_collider_get.AttackColliderMode){
            attack_collider_get.AttackColliderMode = false;
        }
        if(attack_collider_get != null && audio_attack != null){
            if(attack_collider_sound_script.ColliderMode){
                audio_attack.PlayOneShot(sounds_controller.audios["AttackHit"]);
            }else{
                audio_attack.PlayOneShot(sounds_controller.audios["AttackNone"]);
            }
        }

    }

    public void AttackReset(){
        Debug.Log("リセット Collider");
        foreach(GameObject g in enemy_status.AttackColliders){
            // g.GetComponent<AttackColliderEvent>().OneColliderChange();
            g.GetComponent<Toggle>().isOn = false;
        }
        RandomAttack = Random.Range(0, AttackAnimationParametersLength);
    }
}
