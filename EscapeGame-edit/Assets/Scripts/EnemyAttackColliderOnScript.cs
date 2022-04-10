using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;
public class EnemyAttackColliderOnScript : SerializedMonoBehaviour
{
    EnemyAnimationChange enemy_animation_change;
    public float OnColliderRange;
    public float WaitNextAttackTime = 0;
    GameObject Target;

    EnemyStatus enemy_status;

    EnemyMove enemy_move;

    public bool AttackOn;



    Animator anim;

    Rigidbody2D rigid;

    AttackColliderGetScript attack_collider_get;

    public GameObject AttackSoundObject;

    AudioSource audio_attack;

    SoundsController sounds_controller;

    AttackColliderSound attack_collider_sound_script;

    public string[] AttackAnimationParametersName;

    int AttackAnimationParametersLength;
    int RandomAttack;
    float measureAttackEnd;
    float measureAttackEndNow;
    public bool AttackEnd = true;
    // Start is called before the first frame update
    void Start()
    {
        enemy_animation_change = this.gameObject.GetComponent<EnemyAnimationChange>();
        Target = GameObject.FindWithTag("Player");
        enemy_status = this.gameObject.GetComponent<EnemyStatus>();
        enemy_move = this.gameObject.GetComponent<EnemyMove>();

        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        anim = this.gameObject.GetComponent<Animator>();
        if(AttackSoundObject != null){
            audio_attack = AttackSoundObject.GetComponent<AudioSource>();
            sounds_controller = this.gameObject.GetComponent<SoundsController>();
            attack_collider_sound_script = AttackSoundObject.GetComponent<AttackColliderSound>();
        }
        
        attack_collider_get = this.gameObject.GetComponent<AttackColliderGetScript>();
        AttackAnimationParametersLength = AttackAnimationParametersName.Length;
    }

    // Update is called once per frame
    void Update()
    {
        if(Target == null)
        {
            Target = GameObject.FindWithTag("Player");
        }
        rigid.WakeUp();
        if(OnColliderRange > enemy_move.EnemyToPlayerDistance){
            if(AttackEnd){
                anim.SetTrigger(AttackAnimationParametersName[RandomAttack]);
            }
        }else{
            AttackColliderOff();
        }
        
        if(!AttackEnd){
            measureAttackEnd = AnimatorPlus.GetAnimationClipLength(anim, AttackAnimationParametersName[RandomAttack]) + WaitNextAttackTime;
            measureAttackEndNow += Time.deltaTime;
            if(measureAttackEnd < measureAttackEndNow){
                AttacksEnd();
                measureAttackEndNow = 0;
            }
        }else{
            measureAttackEndNow = 0;
        }

    }

    public void AttackGo(){
        AttackEnd = false;
        RandomAttack = Random.Range(0, AttackAnimationParametersLength);
        // StartCoroutine(, () => {
        //     AttacksEnd();
        // }));
    }

    public void AttackMiddle(){
        if(attack_collider_get.AttackColliderMode){
            attack_collider_get.AttackColliderMode = false;
        }
        foreach(GameObject g in enemy_status.AttackColliders){
            g.SetActive(true);
        }
        if(attack_collider_get != null && audio_attack != null){
            if(attack_collider_sound_script.ColliderMode){
                audio_attack.PlayOneShot(sounds_controller.audios["AttackHit"]);
            }else{
                audio_attack.PlayOneShot(sounds_controller.audios["AttackNone"]);
            }
        }

    }
    public void AttacksEnd(){
        Debug.Log("AttacksEnd----------------------");
        foreach(GameObject g in enemy_status.AttackColliders){
            // g.GetComponent<AttackColliderEvent>().OneColliderChange();
            g.SetActive(false);
        }
        AttackEnd = true;
    }
    public void AttackReset(){
        foreach(GameObject g in enemy_status.AttackColliders){
            // g.GetComponent<AttackColliderEvent>().OneColliderChange();
            g.SetActive(false);
        }
        AttackEnd = true;
    }
    public void AttackColliderOff(){
        foreach(GameObject g in enemy_status.AttackColliders){
            // g.GetComponent<AttackColliderEvent>().OneColliderChange();
            g.SetActive(false);
        }
    }
}
