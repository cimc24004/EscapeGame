using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class SkeletonKingBossControllerScript : MonoBehaviour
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

    float time_Reset;

    bool once = false;

    bool once_magic_go;

    public bool MagicGO;

    public bool MagicGo2;

    bool MagicNow2;

    public bool Attack2Teleport;

    float attack2_time_now;

    bool attack2_once = false;

    bool attack2_animation_once = false;

    public bool MagicNow = false;

    bool MagicOnce = false;

    public bool AttackPermit = true;

    public float MagicCreateTime;

    float MagicCreateTimeNow;

    float MagicOnTimeNow;

    public float MagicOnTime;

    public float WhileMagicGoTime;
    float WhileMagicGoTimeNow;

    public GameObject PositionYMagicAreaObject;
    public GameObject EffectMagicAreaMineBottom;

    Toggle EffectMagicAreaMineBottomToggle;


    public AudioSource MagicSoundSource;

    SoundsController sounds_controller;
    AttackColliderGetScript attack_collider_get;

    SkeletonKingBossMagicController skeleton_king_boss_magic;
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

        EffectMagicAreaMineBottomToggle = EffectMagicAreaMineBottom.GetComponent<Toggle>();
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("AttackColliderGetOfAttackColliderMode" + attack_collider_get.AttackColliderMode);
        rigid.WakeUp();
        // if(attack_collider_1.isOn || attack_collider_2.isOn){
        //     time_Reset += Time.deltaTime;
        //     if(time_Reset > 2){
        //         AttacksReset();
        //         time_Reset = 0;
        //     }else{

        //     }
        // 
        MagicOnTimeNow += Time.deltaTime;
        if(MagicOnTimeNow > MagicOnTime){
            int r = Random.Range(0, 3);
            if(r == 1){
                MagicGO = true;
            }else{
                MagicGo2 = true;
            }

            MagicOnTimeNow = 0;
        }
        if(MagicNow){

            MagicCreateTimeNow += Time.deltaTime;
            if(MagicCreateTime < MagicCreateTimeNow){
                Instantiate(MagicAreaPrefabObject, new Vector2(Player.transform.position.x, PositionYMagicAreaObject.transform.position.y), Quaternion.identity);
                MagicCreateTimeNow = 0;
            }
        }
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
        if(MagicGO && AttackEnd && !MagicGo2){
            AttackPermit = false;
            skeleton_king_boss_move.MovePermit = false;
            if(!attack2_animation_once){
                anim.SetTrigger("MagicStart");
                attack2_animation_once = true;
                EffectMagicAreaMineBottomToggle.isOn = true;
                
            }
            
            WhileMagicGoTimeNow += Time.deltaTime;
            if(WhileMagicGoTimeNow > WhileMagicGoTime){
                MagicGO = false;
            }
            ResetAttacks();
            rigid.velocity = Vector2.zero;
            MagicNow = true;
            MagicGo2 = false;
            once_magic_go = false;
        }else{
            // skeleton_king_boss_move.MoveMode 
            if(!once_magic_go){
                skeleton_king_boss_move.MovePermit = true;
                once_magic_go = true;
            }
            AttackPermit = true;
            attack2_animation_once = false;
            MagicNow = false;
            WhileMagicGoTimeNow = 0;
            EffectMagicAreaMineBottomToggle.isOn = false;
        }
        if(MagicGo2 && AttackEnd){
            AttackPermit = false;
            skeleton_king_boss_move.MovePermit = false; 
            rigid.velocity = Vector2.zero;
            ResetAttacks();
            anim.SetTrigger("MagicStart2");
            // MagicGo2 = false;
            MagicGO = false;
            MagicNow2 = true;
            MagicGo2 = false;
        }
        if(MagicGo2 && MagicGO){
            MagicGo2 = false;
            MagicGO = false;
        }
        if(Mathf.Abs(skeleton_king_boss_move.MeToPlayerDistance) <= AttackRange){
            AttackGo = true;
            once = false;
        }else{

        }

        anim.SetBool("MagicNow", MagicNow);
        if(AttackGo && AttackEnd && AttackPermit){
            AttackGOEvent();
            AttackGo = false;
        }else{

        }
        if(!AttackPermit){
            ResetAttacks();
        }
    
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
        MagicNow = false;
        MagicGO = false;
    }
    public void Magic1Start(){
        MagicSoundSource.PlayOneShot(sounds_controller.audios["Magic1Start"]);
    }
    public void Magic2Start(){
        MagicSoundSource.PlayOneShot(sounds_controller.audios["Magic2Start"]);
        StartCoroutine(skeleton_king_boss_magic.Magic2(0.3f, 1, 10, this.transform.localScale.x));
    }

    public void AttacksEnd(){
        AttackEnd = true;
    }

    private IEnumerator ResetAttackEnd(float time){
        yield return new WaitForSeconds(time);
        AttackEnd = true;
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
