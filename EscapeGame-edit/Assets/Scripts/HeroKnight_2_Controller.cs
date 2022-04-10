using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Sirenix.OdinInspector;
public class HeroKnight_2_Controller : MonoBehaviour
{
    public AttackSensorRange attack_sensor_range;
    public string AttackAnimationName = "Attack1";
    public float MoveRange = 5;
    public float AttackRange;
    public float StopRange = 1;
    public AudioSource AttackSoundSource;
    private GameObject Player;
    private Rigidbody2D rigid;
    private Animator anim;
    private AttackColliderGetScript attack_get_script;
    private GroundCheckScript ground_check_script;
    private HeroKnight_2_Move heroknight_2_move;

    private EnemyStatus enemy_status;
    private SoundsController sounds_controller;
    private bool AttackEnd = true;
    private float Attack1StartFromAttack2TimeNow;
    private bool Attack2Mode = false;
    private float AttackAnimationTimeNow;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        anim = this.gameObject.GetComponent<Animator>();
        heroknight_2_move = this.gameObject.GetComponent<HeroKnight_2_Move>();
        ground_check_script = heroknight_2_move.ground_check_script;
        enemy_status = this.gameObject.GetComponent<EnemyStatus>();
        sounds_controller = this.gameObject.GetComponent<SoundsController>();
        attack_get_script = this.gameObject.GetComponent<AttackColliderGetScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if(heroknight_2_move.JumpMode && !ground_check_script.Ground){
            Debug.Log("JumpMode---------------");
            if(attack_sensor_range.AttackSensorHittingMode){
                Debug.Log("AttackSensorHittingMode---------------");
                //ジャンプしてて相手の範囲に入ったら
                if(!Attack2Mode && AttackEnd){
                    anim.SetTrigger("Attack2");
                    Attack2Mode = true;
                }
            }
        }
        if(AttackRange > heroknight_2_move.MineToPlayerDistance){
            if(AttackEnd && !Attack2Mode){
                // Attack1StartFromAttack2TimeNow += Time.deltaTime;
                // if(Attack1StartFromAttack2TimeNow > 1){
                    anim.SetTrigger("Attack1");
                    // Attack1StartFromAttack2TimeNow = 0;
                // }
            }
        }
        if(StopRange > Mathf.Abs(heroknight_2_move.PlayerToMineX)){
            heroknight_2_move.MoveMode = false;
        }
        if(MoveRange > heroknight_2_move.MineToPlayerDistance){
            if(StopRange < Mathf.Abs(heroknight_2_move.PlayerToMineX)){
                if(!heroknight_2_move.JumpMode){
                    heroknight_2_move.MoveMode = true;
                }else{
                    AttacksReset();
                    heroknight_2_move.MoveMode = false;
                }
            }
        }else{
            AttacksReset();
            heroknight_2_move.MoveMode = false;
        }
        if(!AttackEnd){
            AttackAnimationTimeNow += Time.deltaTime;
            if(AttackAnimationTimeNow > AnimatorPlus.GetAnimationClipLength(anim, AttackAnimationName)){
                if(AttackAnimationName == "Attack1"){
                    AttacksEnd();
                }else if(AttackAnimationName == "Attack2"){
                    if(AttackAnimationTimeNow > (AnimatorPlus.GetAnimationClipLength(anim, AttackAnimationName) + 2)){
                        AttacksEnd();
                    }
                }
                AttackAnimationTimeNow = 0;
            }
        }
    }
    public void AttacksStart(){
        AttackEnd = false;
    }

    public void AttacksMiddle(){
        EnemyStatus.AttackParameterKey attack_param_key = enemy_status.AttackParameterKeyFindByName(AttackAnimationName);

        AttackColliderEvent attack_col = attack_param_key.AttackColliderEvent;

        attack_col.gameObject.SetActive(true);
        if(attack_get_script.AttackColliderMode){
            AttackSoundSource.PlayOneShot(sounds_controller.audios["AttackHit"]);
        }else{
            AttackSoundSource.PlayOneShot(sounds_controller.audios["AttackNone"]);
        }
        attack_get_script.AttackColliderMode = false;
    }
    public void AttacksEnd(){
        GameObjectPlus.AllSetActive(enemy_status.AttackColliders, false);
        
        AttackEnd = true;
        Attack2Mode = false;
    }
    public void AttacksReset(){
        GameObjectPlus.AllSetActive(enemy_status.AttackColliders, false);
        // AttackEnd = true;
        Attack2Mode = false;
    }
    public void AllSetAttackColActiveOff(){
        GameObjectPlus.AllSetActive(enemy_status.AttackColliders, false);
    }
    public void Attack1Start(){
        AttackAnimationName = "Attack1";

    }
    public void Attack2Start(){
        AttackAnimationName = "Attack2";
    }
}
