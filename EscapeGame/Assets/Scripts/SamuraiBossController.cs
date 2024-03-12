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
    float EnemyFromPlayerDistance;

    float AttackStoreTimeNow;

    public bool Teleprt;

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
    private AttackToTarget attack_to_target;

    public GameObject SlashStore;

    Toggle SlashStoreToggle;

    AudioSource collider_sound_source;

    private BossStatus samurai_boss_status;

    AudioSource SlashStoreAudioSource;

    public bool TeleportGO;

    public float TeleporingSpriteCreateTime;

    public float TeleportingSpeed;

    public float TeleportingWhileTime;

    public GameObject TeleportPrefabObject;
    public AttackColliderCheck attack_collider_check;
    float TeleporingSpriteCreateTimeNow;
    float TeleportingWhileTimeNow;
    public bool Summon;
    public bool SummonPermit = false;
    public GameObject SummonPrefab;

    bool once;
    public bool PlayerThrough = false;

    bool once_2;

    float TeleportDirection;
    public float SummonWaitTime = 0f;
    private float SummonWaitTimeNow = 0f;
    // Start is called before the first frame update
    void Start()
    {
        sounds_controller = this.gameObject.GetComponent<SoundsController>();
        samurai_boss_move = this.gameObject.GetComponent<SamuraiBossMoveScript>();
        anim = this.gameObject.GetComponent<Animator>();
        Player = GameObject.FindWithTag("Player");
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        SlashStoreToggle = SlashStore.GetComponent<Toggle>();
        SlashStoreAudioSource = SlashStore.GetComponent<AudioSource>();
        samurai_boss_status = this.gameObject.GetComponent<BossStatus>();
        attack_to_target = this.gameObject.GetComponent<AttackToTarget>();
        // enemy_attack_collider_on = this.gameObject.GetComponent<EnemyAttackColliderOnScript>();
    }

    // Update is called once per frame
    void Update()
    {
        rigid.WakeUp();
        int RandomSlashAttack = Random.Range(0, 800);
        if(RandomSlashAttack == 5){
            SlashAttack = true;
        }
        EnemyFromPlayerDistance = this.transform.position.x - Player.transform.position.x;
        if(AttackColliderRange >= Mathf.Abs(EnemyFromPlayerDistance)){
            samurai_boss_move.MoveMode = false;
            Attack = true;
            // enemy_attack_collider_on.AttackOn = true;
        }else{
            Attack = false;
            samurai_boss_move.MoveMode = true;
            ResetAttacks();
            // enemy_attack_collider_on.AttackOn = false;
        }
        if (SummonPermit && !samurai_boss_status.AttackedMode)
        {
            SummonWaitTimeNow += Time.deltaTime;
            if (SummonWaitTimeNow > SummonWaitTime)
            {
                int Random = UnityEngine.Random.Range(1, 10);
                if (Random == 5)
                {
                    Summon = true;
                }
                SummonWaitTimeNow = 0;
            }
            if (Summon)
            {
                SummonRun();
                Summon = false;
            }
        }

        // if(samurai_boss_status.AttackedMode){
        //     ResetAttacks();
        // }
        if(SlashAttack && !samurai_boss_status.Death)
        {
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
        }
        else{

            SlashStoreToggle.isOn = false;
            AttackStoreTimeNow = 0;
            AttackSlashCreateWhileTimeNow = 0;
            AttackSlashCreateTimeNow = 0;
            AttackSlashCreateStartTimeNow = 0;
            // samurai_boss_move.MoveMode = true;
        }
        if(TeleportGO){
            if (!once_2)
            {
                TeleportDirection = this.transform.localScale.x;
                once_2 = true;
                ResetAttacks();
            }
            TeleporingSpriteCreateTimeNow += Time.deltaTime;
            TeleportingWhileTimeNow += Time.deltaTime;
            if (TeleporingSpriteCreateTime < TeleporingSpriteCreateTimeNow)
            {
                TeleporingSpriteCreate();
                TeleporingSpriteCreateTimeNow = 0;
            }
            rigid.velocity = new Vector2(TeleportingSpeed * TeleportDirection, rigid.velocity.y);
            once = false;
            if(Mathf.Abs(this.transform.position.x - Player.transform.position.x) <= 1)
            {
                PlayerThrough = true;
 
            }
            if (PlayerThrough)
            {
                if (TeleportingWhileTimeNow > TeleportingWhileTime)
                {
                    TeleportGO = false;
                }
            }
        }
        else
        {
            if (!once)
            {
                samurai_boss_move.speed = samurai_boss_move.InitSpeed;
                once = true;
            }
            TeleporingSpriteCreateTimeNow = 0;
            TeleportingWhileTimeNow = 0;
            PlayerThrough = false;
            once_2 = false;
        }
        if(samurai_boss_status.Death == false){
            anim.SetBool("Teleport", TeleportGO);
        }
        anim.SetBool("AttackStore", SlashAttack);
        // if(samurai_boss_status.AttackedMode){
        //     ResetAttacks();
        // }
        if(Attack && AttackPermit && !samurai_boss_status.AttackedMode){
            if(AttackEnd && !SlashAttack){
                if(!Attack1 && !Attack2){
                    anim.SetTrigger("Attack1");
                    samurai_boss_status.AttackNowAnimationName = "Attack1";
                }
                else if(Attack2 == false && Attack1 == true){
                    anim.SetTrigger("Attack2");
                    samurai_boss_status.AttackNowAnimationName = "Attack2";
                }
            }
            // Attack = false;
        }else{
            // ResetAttacks();
        }
        if (!AttackEnd)
        {
            if (samurai_boss_status.AttackAmountChangeByAttackAnimationNameMode)
            {
                samurai_boss_status.Attack = samurai_boss_status.AttackAnimationNameAndAttackAmount[samurai_boss_status.AttackNowAnimationName];
            }
        }
    }

    public void AttackStart(){
        AttackEnd = false;
    }

    public void Attack1Start(){
        Attack1 = true;
        Attack2 = false;
    }

    public void Attack2Start(){
        Attack2 = true;
        Attack1 = false;
    }

    public void AttacksEnd(){
        AttackEnd = true;
    }

    public void AttacksMiddle(){
        if (attack_collider_check.Collider)
        {
            //‰¹ŠÖŒW
            attack_to_target.Attack(AttackToTarget.Target.Player, samurai_boss_status.Attack);
        }
        else
        {

        }
    }
    public void TeleportAnimationFalse(){
        TeleportGO = false;
        anim.SetBool("Teleport", false);
        anim.SetBool("AttackStore", false);
        SlashAttack = false;
    }
    public void TeleportGOTrue(int random_percent)
    {
        var r = Random.Range(0, random_percent);

        if(r == 1)
        {
            TeleportGO = true;
        }
    }

    public void ResetAttacks()
    {
        Attack1 = false;
        Attack2 = false;
        AttackEnd = true;
    }

    public void CreateSlashAttack(){
        GameObject SlashObject = Instantiate(samurai_boss_status.long_attack_object_status["Slash"].LongAttackObject, SlashPosition.transform.position, Quaternion.identity);
        AttackObject attack_object = SlashObject.GetComponent<AttackObject>();
        attack_object.Attack = samurai_boss_status.long_attack_object_status["Slash"].AttackPower;
        attack_object.ParentEnemyOrBossGameObject = this.gameObject;
        SlashAttackScript slash_attack_script = SlashObject.GetComponent<SlashAttackScript>();
        slash_attack_script.Direction = this.transform.position.x - Player.transform.position.x > 0 ? -1 : 1;
    }
    public void TeleporingSpriteCreate()
    {
        GameObject TeleportObject = Instantiate(TeleportPrefabObject, this.transform.position, Quaternion.identity);
        SamuraiTeleportingScript samurai_teleport_script = TeleportObject.GetComponent<SamuraiTeleportingScript>();
        samurai_teleport_script.Direction = this.transform.localScale;

    }
    public void SummonRun(){
        Vector2 create_position = new Vector2(this.transform.position.x + Random.Range(1, 5), this.transform.position.y);
        Instantiate(SummonPrefab, create_position, Quaternion.identity);
    }
    public void IsOnAudioPlay(bool ison){
        if(ison == true){
            SlashStoreAudioSource.Play();
        }
    }
}
