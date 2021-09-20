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

    BossStatus boss_status;
    SoundChnageAttack sound_change_attack_script;

    KingBossMagicScript king_boss_magic;

    AttackColliderGetScript attack_collider_get;
    bool once = false;

    bool once_2 = false;

    public bool Attack_Around = false;
    public bool AttackColiderMode;

    public float NextPermitAttackTime;
    float NextAttackTime;

    public float WaitLightingTime;
    public float WaitSummonTime;

    public float StartLightingTime;

    public float LightingWhileTime;
    public float WhileSummonTime;

    public float StartSummonTime;

    public float AwaikingWhileTime;

    public bool SummonGO;
    public bool LightingGO;

    
    float NextAttackStartTime;
    float LightingNowTime;
    float SummonTimeNow;

    float LightingStartTimeNow;

    float SummonStartTimeNow;

    float SummonWhileTimeNow;
    float LightingWhileTimeNow;
    float AwaikingWhileTimeNow;

    float player_me_x_one;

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
        boss_status = this.gameObject.GetComponent<BossStatus>();
        StartCoroutine(SummonStart(StartSummonTime));
        
        attack_collider_get = this.gameObject.GetComponent<AttackColliderGetScript>();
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

        if(X_PlayerToMe_Distance > 0.1f){
            player_me_x_one = 1;
        }else{
            player_me_x_one = -1;
        }

        LightingNowTime += Time.deltaTime;
        SummonTimeNow += Time.deltaTime;
        LightingStartTimeNow += Time.deltaTime;
        
        if(LightingStartTimeNow > StartLightingTime){
            if(AwaikingWhileTimeNow < AwaikingWhileTime){
                AwaikingWhileTimeNow += Time.deltaTime;
                bool block = false;
                PlayerSwordManControllerScript player_sword_man_controller = Player.GetComponent<PlayerSwordManControllerScript>();
                if(player_sword_man_controller != null){
                    if(player_sword_man_controller.BlockMode){
                        block = true;
                    }
                }
                if(!block){
                    Player.GetComponent<Rigidbody2D>().AddForce(new Vector2((player_me_x_one * -1 * 20), 10));
                }
            }

            if(!once_2){
                LightingGO = true;
                once_2 = true;
            }
        }

        if(SummonGO){
            boss_status.AttackedPermit = true;
            if(SummonTimeNow > WaitSummonTime){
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
            LightingWhileTimeNow += Time.deltaTime;

            if(LightingWhileTimeNow > LightingWhileTime){
                LightingReset();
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
        if(attack_collider_get.AttackColliderMode){
            sound_change_attack_script.AudioPlay(AttackMode.AttackHit);
            attack_collider_get.AttackColliderMode = false;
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

    public IEnumerator SummonStart(float waitTime){
        yield return new WaitForSeconds(waitTime);
        SummonGO = true;
    }

    public void LightingReset(){
        LightingGO = false;
        LightingStartTimeNow = 0;
        LightingWhileTimeNow = 0;
        AwaikingWhileTimeNow = 0;
        once_2 = false;
    }
}
