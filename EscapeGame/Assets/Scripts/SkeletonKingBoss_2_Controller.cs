using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class SkeletonKingBoss_2_Controller : MonoBehaviour
{

    public GameObject AttackSoundObject;
    AudioSource attack_sound_source;

    public bool AttackGo;

    public bool AttackEnd = true;

    public bool Attack_1, Attack_2;

    public float AttackRange;

    private BossStatus boss_status;
    Animator anim;

    Rigidbody2D rigid;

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

    SkeletonKingBossMagicController skeleton_king_boss_magic;

    float MagicGo1TimeNow;

    float MagicAwayTimeNow;

    public float Magic_go_1_time;

    public float MagicAwayTime;

    public float MagicSwordCreateTime;

    public float StartOnceMagicSwordTime;
    
    public int MagicSwordCreateCount;

    public AttackColliderCheck attack_collider_check; 
    // Start is called before the first frame update
    void Start()
    {
        anim = this.gameObject.GetComponent<Animator>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        skeleton_king_boss_move = this.gameObject.GetComponent<SkeletonKingBossMoveScript>();
        skeleton_king_boss_magic = this.gameObject.GetComponent<SkeletonKingBossMagicController>();
        attack_sound_source = AttackSoundObject.GetComponent<AudioSource>();
        sounds_controller = this.gameObject.GetComponent<SoundsController>();
        MagicGo1TimeNow = StartOnceMagicSwordTime;
        boss_status = this.gameObject.GetComponent<BossStatus>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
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
        boss_status.AttackEnd = this.AttackEnd;
        if (Magic_go_1_time < MagicGo1TimeNow){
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
            boss_status.AttackNowAnimationName = "Attack1";
        }else if(Attack_1 && !Attack_2){
            anim.SetTrigger("Attack2");
            boss_status.AttackNowAnimationName = "Attack2";
        }
        else
        {
            ResetAttacks();
        }
    }

    public void AttackStart(){
        AttackEnd = false;
    }
    public void Attack2Event(){
        MakeT<bool> TargetValue = new MakeT<bool>();
        
        Attack2Teleport = true;
        StartCoroutine(TargetValue.ChangeValueByTime(false, 0.5f, (value => {
            Attack2Teleport = value;
        })));
        // coroutine.Move
        attack_sound_source.PlayOneShot(sounds_controller.audios["Attack2"]);
    }
    public void Attack1Start(){
        Attack_1 = true;
        Attack_2 = false;
        
        StartCoroutine(ResetAttackEnd(1));
    }

    public void Attack2Start(){
        Attack_2 = true;
        Attack_1 = false;
        AttackPermit = false;
        MakeT<bool> AttackPermitChange = new MakeT<bool>();
        StartCoroutine(ResetAttackEnd(1.1f));
        StartCoroutine(AttackPermitChange.ChangeValueByTime(true, 3, (value) => {
            AttackPermit = true;
        }));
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
    }

    public void AttacksMiddle(){
        if (boss_status.AttackPermit)
        {
            if (attack_collider_check.Collider)
            {
                PlayerStatus player_status = attack_collider_check.Targets[0].gameObject.GetComponent<PlayerStatus>();
                player_status.Attacked(boss_status.Attack);
            }
            else
            {

            }
        }

    }


    public void ResetAttacks()
    {
        Debug.Log("ResetAttacks---------------------");
        Attack_1 = false;
        Attack_2 = false;
        AttackEnd = true;
        attack2_once = false;
    }
}
