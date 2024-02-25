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
    private GroundCheckScript ground_check_script;
    private HeroKnight_2_Move heroknight_2_move;

    private SoundsController sounds_controller;
    public bool AttackEnd = true;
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
        sounds_controller = this.gameObject.GetComponent<SoundsController>();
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


    }
    public void AttacksEnd(){
        
        AttackEnd = true;
        Attack2Mode = false;
    }
    public void AttacksReset(){
        // AttackEnd = true;
        Attack2Mode = false;
    }
    public void AllSetAttackColActiveOff(){
    }
    public void Attack1Start(){
        AttackAnimationName = "Attack1";

    }
    public void Attack2Start(){
        AttackAnimationName = "Attack2";
    }
}
