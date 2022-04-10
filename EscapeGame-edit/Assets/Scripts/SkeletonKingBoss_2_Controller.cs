using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class SkeletonKingBoss_2_Controller : MonoBehaviour
{
    public GameObject AttackCollider1Object, AttackCollider2Object;

    public GameObject AttackSoundObject;
    AudioSource attack_sound_source;
    Toggle attack_collider_1, attack_collider_2;

    public bool AttackGo;

    public bool AttackEnd = true;

    public bool Attack_1, Attack_2;

    public float AttackRange;


    Animator anim;

    Rigidbody2D rigid;

    GameObject Player;

    SkeletonKingBossMoveScript skeleton_king_boss_move;

    public GameObject TeleportingPrefabObject;

    public GameObject MagicAreaPrefabObject;

    bool once = false;


    public bool MagicGO;


    public bool MagicNow;
    public bool Attack2Teleport;

    float attack2_time_now;

    bool attack2_once = false;



    public bool AttackPermit = true;


    public GameObject PositionYMagicAreaObject;
    public GameObject EffectMagicAreaMineBottom;

    Toggle EffectMagicAreaMineBottomToggle;


    public AudioSource MagicSoundSource;

    SoundsController sounds_controller;
    AttackColliderGetScript attack_collider_get;

    SkeletonKingBossMagicController skeleton_king_boss_magic;

    float MagicGo1TimeNow;

    float MagicAwayTimeNow;

    public float Magic_go_1_time;

    public float MagicAwayTime;

    public float MagicSwordCreateTime;

    public float StartOnceMagicSwordTime;
    
    public int MagicSwordCreateCount;

    float StartOnceMagicSwordTimeNow;

    // Start is called before the first frame update
    void Start()
    {
        attack_collider_1 = AttackCollider1Object.GetComponent<Toggle>();
        attack_collider_2 = AttackCollider2Object.GetComponent<Toggle>();
        anim = this.gameObject.GetComponent<Animator>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        skeleton_king_boss_move = this.gameObject.GetComponent<SkeletonKingBossMoveScript>();
        skeleton_king_boss_magic = this.gameObject.GetComponent<SkeletonKingBossMagicController>();
        Player = GameObject.FindWithTag("Player");
        attack_sound_source = AttackSoundObject.GetComponent<AudioSource>();
        sounds_controller = this.gameObject.GetComponent<SoundsController>();
        attack_collider_get = this.gameObject.GetComponent<AttackColliderGetScript>();
        MagicGo1TimeNow = StartOnceMagicSwordTime;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Debug.Log(attack_collider_get);
        Debug.Log("AttackColliderGetOfAttackColliderMode" + attack_collider_get.AttackColliderMode);
        rigid.WakeUp();

        if(Attack2Teleport){
            attack2_time_now += Time.deltaTime;
            // if(!attack2_once){
                skeleton_king_boss_move.DirectionChangePermit = false;
                skeleton_king_boss_move.MovePermit = false;
                if(!attack2_once){
                    // attack_sound_source.PlayOneShot(sounds_controller.audios["Attack2"]);
                    rigid.velocity = Vector2.zero;
                    // AttackPermit = false;
                    attack2_once = true;
                }
                rigid.velocity = new Vector2(skeleton_king_boss_move.MoveSpeed * 3 * this.transform.localScale.x,rigid.velocity.y);
                Debug.Log("---------------------ATTACK2_ONCE-----------");
            // }
            if(attack2_time_now > 0.1f){
                GameObject TeleportingObject = Instantiate(TeleportingPrefabObject, this.transform.position, Quaternion.identity);
                TeleportingObject.transform.localScale = this.transform.localScale;
                attack2_time_now = 0;
            }
        }else{
            // if(!AttackPermit){
            //      MakeT<bool> AttackPermitChange = new MakeT<bool>();
            //     StartCoroutine(AttackPermitChange.ChangeValueByTime(true, 1, (x) => {
            //         AttackPermit = true;
            //     }));
            // }
            attack2_once = false;
            skeleton_king_boss_move.MovePermit = true;
            skeleton_king_boss_move.DirectionChangePermit = true;
        }
        MagicGo1TimeNow += Time.deltaTime;

        StartOnceMagicSwordTimeNow += Time.deltaTime;
        if(Magic_go_1_time < MagicGo1TimeNow){
            MagicGO = true;
            MagicGo1TimeNow = 0;

        }
        if(MagicGO){
            anim.SetTrigger("MagicStart");
            MagicNow = true;
            MagicGO = false;
            AttackGo = false;
        }
        if(MagicNow){
            AttackGo = false;
            skeleton_king_boss_move.MovePermit = false;
            skeleton_king_boss_move.MoveNow = false;
            AttackPermit = false;
            ResetAttacks();
            MagicAwayTimeNow += Time.deltaTime;
            if(MagicAwayTime < MagicAwayTimeNow){
                MagicNow = false;
            }
        }else{
            AttackPermit = true;
            skeleton_king_boss_move.MovePermit = true;
            MagicAwayTimeNow = 0;
        }


        anim.SetBool("MagicNow", MagicNow);
        
        if(Mathf.Abs(skeleton_king_boss_move.MeToPlayerDistance) <= AttackRange){
            AttackGo = true;
            once = false;
        }else{

        }
        if(AttackGo && AttackEnd && AttackPermit){
            AttackGOEvent();
            AttackGo = false;
        }else{

        }
        // if(!AttackPermit){
        //     ResetAttacks();
        // }
    
    }

    public void AttackGOEvent(){
        if(!Attack_1 && !Attack_2){
            anim.SetTrigger("Attack1");
        }else if(Attack_1 && !Attack_2){
            anim.SetTrigger("Attack2");
        }else{
            ResetAttacks();
        }
    }

    public void AttackStart(){
        attack_collider_1.isOn = false;
        attack_collider_2.isOn = false;
        AttackEnd = false;
        
        Debug.Log("AttacksStartssssss---------------------");
    }
    public void Attack2Event(){
        MakeT<bool> TargetValue = new MakeT<bool>();
        
        Attack2Teleport = true;
        StartCoroutine(TargetValue.ChangeValueByTime(false, 0.5f, (value => {
            Debug.Log("------------------------");
            Attack2Teleport = value;
        })));
        // coroutine.Move
        attack_sound_source.PlayOneShot(sounds_controller.audios["Attack2"]);
    }
    public void Attack1Start(){
        attack_collider_1.isOn = true;
        attack_collider_2.isOn = false;
        Attack_1 = true;
        Attack_2 = false;
        
        StartCoroutine(ResetAttackEnd(1));
    }

    public void Attack2Start(){
        attack_collider_1.isOn = false;
        attack_collider_2.isOn = true;
        Attack_2 = true;
        Attack_1 = false;
        AttackPermit = false;
        MakeT<bool> AttackPermitChange = new MakeT<bool>();
        StartCoroutine(ResetAttackEnd(1.1f));
        StartCoroutine(AttackPermitChange.ChangeValueByTime(true, 3, (value) => {
            AttackPermit = true;
        }));
    }

    public void AttackHideIson(){
        attack_collider_1.isOn = false;
        attack_collider_2.isOn = false;
    }

    public void MagicReset(){
        MagicGO = false;
    }
    public void Magic1Start(){
        Debug.Log(sounds_controller.audios["Magic1Start"]);
        Debug.Log(MagicSoundSource);
        MagicSoundSource.PlayOneShot(sounds_controller.audios["Magic1Start"]);
        MagicGO = false;
    }
    
    public void Magic1End(){
        MagicNow = true;
    }

    public void MagicGo(){
        StartCoroutine(skeleton_king_boss_magic.MagicSword(MagicSwordCreateTime, SkeletonKingBossMagicController.MagicSwordShape.None, MagicSwordCreateCount));
    }

    public void AttacksEnd(){
        AttackEnd = true;
    }

    private IEnumerator ResetAttackEnd(float time){
        yield return new WaitForSeconds(time);
        AttackEnd = true;
        AttackHideIson();
    }

    public void AttacksMiddle(){
        StartCoroutine(SoundPlay());
    }

    IEnumerator SoundPlay(){
        yield return null;
        if(attack_collider_get.AttackColliderMode){
            attack_sound_source.PlayOneShot(sounds_controller.audios["AttackHit"]);
        }else{
            attack_sound_source.PlayOneShot(sounds_controller.audios["AttackNone"]);
        }
    }

    public void ResetAttacks()
    {
        Debug.Log("ResetAttacks---------------------");
        Attack_1 = false;
        Attack_2 = false;
        AttackEnd = true;
        attack_collider_1.isOn = false;
        attack_collider_2.isOn = false;
        attack2_once = false;
    }
}
