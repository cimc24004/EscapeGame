using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class KingBossControllerScript : MonoBehaviour
{
    Animator anim;
    Rigidbody2D rigid;
    public bool AttackGO;
    public bool AttackPermit = true;
    public bool Attack1;
    public bool Attack2;
    public bool Attack3;

    public bool LightingCreatingPermit = true;
    public bool Attack3End;
    public bool AttackEnd = true;

    public float LightingAttackRange;
    public GameObject Attack1_Object;
    public GameObject Attack2_Object;
    public GameObject Attack3_Object;

    public GameObject AttackSoundObject;

    GameObject Player;

    Toggle Attack1_toggle;
    Toggle Attack2_toggle;
    Toggle Attack3_toggle;

    float X_PlayerToMe_Distance;

    public float RangeAttack;

    KingBossMoveScript king_boss_move;
    KingBossControllerScript king_boss_controller;
    KingBossStatusScript king_boss_status;
    SoundChnageAttack sound_change_attack_script;

    KingBossMagicScript king_boss_magic;
    public bool once = false;

    public bool Attack_Around = false;
    public bool AttackColiderMode;

    public float NextPermitAttackTime;
    float NextAttackTime;

    public float WaitLightingTime;
    public float WaitSummonTime;

    public float LightingWhileTime;
    public float WhileSummonTime;

    public bool SummonGO;
    public bool LightingGO;

    
    float NextAttackStartTime;
    float LightingNowTime;
    float SummonTimeNow;

    float SummonWhileTimeNow;
    float LightingWhileTimeNow;

    // Start is called before the first frame update
    void Start()
    {
        anim = this.gameObject.GetComponent<Animator>();
        Attack1_toggle = Attack1_Object.GetComponent<Toggle>();
        Attack2_toggle = Attack2_Object.GetComponent<Toggle>();
        Attack3_toggle = Attack3_Object.GetComponent<Toggle>();
        Player = GameObject.FindWithTag("Player");
        ResetAttacks();
        Attack1_Object.SetActive(false);
        Attack2_Object.SetActive(false);
        Attack3_Object.SetActive(false);
        king_boss_move = this.gameObject.GetComponent<KingBossMoveScript>();
        king_boss_controller = this.gameObject.GetComponent<KingBossControllerScript>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        king_boss_status = this.gameObject.GetComponent<KingBossStatusScript>();
        sound_change_attack_script = AttackSoundObject.GetComponent<SoundChnageAttack>();
        king_boss_magic = this.gameObject.GetComponent<KingBossMagicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Player == null){
            Player = GameObject.FindWithTag("Player");
        }
        X_PlayerToMe_Distance = this.transform.position.x - Player.transform.position.x;
        if(RangeAttack > Mathf.Abs(X_PlayerToMe_Distance)){
            king_boss_move.MoveMode = false;
            AttackGO = true;
        }else if(RangeAttack + 1f < Mathf.Abs(X_PlayerToMe_Distance)){
            // king_boss_controller.ResetAttacks();
            king_boss_move.MoveMode = true;
            AttackGO = false;
        }
        LightingNowTime += Time.deltaTime;
        SummonTimeNow += Time.deltaTime;


        if(SummonGO){

            Debug.Log("WaitSummonTime: " + WaitSummonTime);
            Debug.Log(SummonTimeNow);

            if(SummonTimeNow > WaitSummonTime){
                Debug.Log("SummonTimeNowのなかですううううううIFIFFIIF");
                king_boss_magic.SummonEnemy();
                SummonTimeNow = 0;
            }

            rigid.velocity = Vector2.zero;
            anim.SetTrigger("MagicOn");
            king_boss_move.enabled = false;

            SummonWhileTimeNow += Time.deltaTime;

            if(SummonWhileTimeNow > WhileSummonTime){
                SummonGO = false;
                SummonWhileTimeNow = 0;
            }

        }else{
            king_boss_move.enabled = true;
        }
        
        if(LightingGO && LightingCreatingPermit){

            if(LightingNowTime > WaitLightingTime){
                rigid.velocity = Vector2.zero;
                king_boss_magic.LightingCreate();
                LightingNowTime = 0;
            }
            king_boss_move.enabled = false;

            if(LightingWhileTimeNow > LightingWhileTime){
                LightingGO = false;
                LightingWhileTimeNow = 0;
            }            

            anim.SetTrigger("MagicOn");
        }else{
            king_boss_move.enabled = true;
        }
        NextAttackTime += Time.deltaTime;
        if(NextAttackTime > NextPermitAttackTime){
            if(AttackGO){
                if(AttackEnd && AttackPermit){  
                    if(!Attack1 && !Attack2 && !Attack3){
                        // AttackEnd = true;
                        if(!Attack_Around){
                            anim.SetTrigger("Attack1");
                        }else{
                            anim.SetTrigger("Attack1");
                        }
                    }else if(!Attack2 && Attack1 && !Attack3){
                        // AttackEnd = true;
                        anim.SetTrigger("Attack2");
                    }else if(!Attack3 && Attack1 && Attack2){
                        // AttackEnd = true;
                            anim.SetTrigger("Attack3");

                        Attack_Around = true;
                    }
                }
                AttackGO = false;
            }
            NextAttackTime = 0;
        }
    }
    
    public void ResetAttacks()
    {
        Attack1 = false;
        Attack2 = false;
        Attack3 = false;
        AttackEnd = true;

        Attack1_toggle.isOn = false;
        Attack2_toggle.isOn = false;
        Attack3_toggle.isOn = false;
    }
    public void AttacksStart(){
        AttackEnd = false;
    }

    public void Attack1Start(){
        Attack1_toggle.isOn = true;

        Attack1 = true;
        
        Attack3End = false;
        // Attack1_Object.isOn = true;
    }
    public void Attack2Start(){
        Attack2_toggle.isOn = true;
        Attack2 = true;

    }
    public void Attack3Start(){
        Attack3_toggle.isOn = true;
        Attack3 = false;
        Attack1 = false;
        Attack2 = false;
        Attack3End = true;
    }

    public void AttacksMiddle(){
        if(AttackColiderMode){
            sound_change_attack_script.AudioPlay(AttackMode.AttackHit);
            AttackColiderMode = false;
        }else{
            sound_change_attack_script.AudioPlay(AttackMode.AttackNone);
        }
    }

    public void AttacksEnd(){
        AttackEnd = true;
        // Attack1_collider_toggle.isOn = false;
        // Attack2_collider_toggle.isOn = false;
        // Attack3_collider_toggle.isOn = false;
        Attack1_toggle.isOn = false;
        Attack2_toggle.isOn = false;
        Attack3_toggle.isOn = false;
    }

}
