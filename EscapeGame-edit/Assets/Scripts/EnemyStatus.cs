using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;
using UnityEngine.Events;

using DG.Tweening;

public class EnemyStatus : SerializedMonoBehaviour
{
    public class AttackParameterValue{
        public float Attack;
        public Vector2 KnockPower;
    }
    public class AttackParameterKey{
        public string AttackAnimationName;
        public AttackColliderEvent AttackColliderEvent;
    }
    public bool Damage = false;
    private Animator anim;
    private Rigidbody2D rigid;
    public float HP;
    public float MaxHP;


    [HideIf("AttackParameterMode")]
    public float Attack;
    public bool AttackParameterMode = false;
    
    [ShowIf("AttackParameterMode")]
    public Dictionary<AttackParameterKey, AttackParameterValue> Attack_Parameter = new Dictionary<AttackParameterKey, AttackParameterValue>();
    

    public bool Dead;

    public bool DeadAnimationExist;

    public PlayerSwordManControllerScript PlayerControllerScript;
    public PlayerGunManControllerScript PlayerGunManControllerScript;
    private ChaseToPlayer chase_to_player;
    public Vector2 KnockPower = new Vector2(0.9f, 0.9f);

    public Vector2 KnockedPowerDefense;

    public GameObject[] AttackColliders;
    private PlayerStatus player_status;
    private PlayerStatusGunMan player_status_gun_man;

    private EnemyAnimationChange enemy_animation_change;

    private HitEffectActiveScript hit_effect_active_script;

    private GameObject Player;


    public bool AttackedPermit = true;
    public float AttackedPermitTime = 0;
    [HideInInspector]
    public float AttackedPermitTimeInit = 0;

    public string DamageAnimationName = "Damage";
    [ShowIf("DeadAnimationExist")]
    public string DeathAnimationName = "Death";
    [HideIf("DeadAnimationExist")]
    public float DeathAfterTime;

    public UnityEvent DeadEvent;

    public UnityEvent UpdateHPDeathEvent;
    
    public UnityEvent ParriedStartEvent;

    public UnityEvent ParriedEndEvent;
    public UnityEvent AttackedEvent;

    public float ParriedPermitTime = 4;

    public float ParriedPermitTimeNow = 0;
    [HideInInspector]
    public bool ParriedEventStart = false;

    float animInitSpeed = 0;
    Vector2 FixedLocalScaleValue;

    public string ParriedAnimationString = "Idle";


    bool once = false;

    EnemyAttackColliderOnScript attack_collider_on;

    Tweener tweener;

    bool Blinking;

    public bool ArrowMan;

    private bool once_event_parried;
    public bool GroundedAnimationOn;
    [ShowIf("GroundedAnimationOn")]
    public GroundCheckScript ground_check_script;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        anim = GetComponent<Animator>();
        rigid = GetComponent<Rigidbody2D>();
        MaxHP = HP;
        PlayerControllerScript = Player.GetComponent<PlayerSwordManControllerScript>();
        PlayerGunManControllerScript = Player.GetComponent<PlayerGunManControllerScript>();

        attack_collider_on = this.gameObject.GetComponent<EnemyAttackColliderOnScript>();
        chase_to_player = this.gameObject.GetComponent<ChaseToPlayer>();

        player_status = Player.GetComponent<PlayerStatus>();
        player_status_gun_man = Player.GetComponent<PlayerStatusGunMan>();

        hit_effect_active_script = this.gameObject.GetComponent<HitEffectActiveScript>();

        enemy_animation_change = this.gameObject.GetComponent<EnemyAnimationChange>();
        AttackedPermitTimeInit = AttackedPermitTime;


        if(AttackParameterMode){
            foreach(KeyValuePair<AttackParameterKey, AttackParameterValue> attack_param in Attack_Parameter){
                attack_param.Key.AttackColliderEvent.Attack = attack_param.Value.Attack;
                attack_param.Key.AttackColliderEvent.KnockPower = attack_param.Value.KnockPower;
            }
        }
        else if(!AttackParameterMode){
            foreach(GameObject AttackColider in AttackColliders){
                AttackColliderEvent attack_colider_event = AttackColider.GetComponent<AttackColliderEvent>();
                attack_colider_event.Attack = this.Attack;
                attack_colider_event.KnockPower = this.KnockPower;
            }
        }


        ParriedStartEvent.AddListener(() => {
            anim.Play(ParriedAnimationString, 0, 0);
            if(attack_collider_on != null){
                attack_collider_on.AttackReset();
            }
            FixedLocalScaleValue = this.transform.localScale;
            rigid.velocity = Vector2.zero;

            ParriedEventStart = true;
        });

    }

    // Update is called once per frame
    void Update()
    {
        if(Player == null)
        {
            Player = GameObject.FindWithTag("Player");
        }
        if (PlayerControllerScript == null && PlayerGunManControllerScript == null && player_status == null && player_status_gun_man == null)
        {
            PlayerControllerScript = Player.GetComponent<PlayerSwordManControllerScript>();
            PlayerGunManControllerScript = Player.GetComponent<PlayerGunManControllerScript>();
            player_status = Player.GetComponent<PlayerStatus>();
            player_status_gun_man = Player.GetComponent<PlayerStatusGunMan>();

        }
        if(Blinking){
            StartCoroutine(BlinkingChange(AttackedPermitTime));
            Blinking = false;
        }
        if (GroundedAnimationOn)
        {
            anim.SetBool("Grounded", ground_check_script.Ground);
        }
        // rigid.WakeUp();
        if (HP <= 0)
        {
            rigid.velocity = Vector2.zero;
            UpdateHPDeathEvent.Invoke();
            AttackedPermit = false;
            if(!once){
                DeadEvent.Invoke();
                if(DeadAnimationExist){
                    anim.SetBool(DeathAnimationName, true);
                }
                once = true;
            }
            if(!DeadAnimationExist){
                Deaded(DeathAfterTime);
            }
        }
        if(ParriedEventStart){
            Debug.Log("パリィされたーーーーきゃーーーーー");
            AttackedPermitTime = 0;
            ParriedPermitTimeNow += Time.deltaTime;
            if(!once_event_parried){
                ParriedStartEvent.Invoke();
                once_event_parried = true;
            }
            this.transform.localScale = FixedLocalScaleValue;
            if(ParriedPermitTimeNow > ParriedPermitTime){
                //パリィされて、動けない時間が終わったとき！
                ParriedEndEvent.Invoke();
                Debug.Log("パリィーーーーEnd-----------------");
                AttackedPermitTime = AttackedPermitTimeInit;
                ParriedPermitTimeNow = 0;
                ParriedEventStart = false;
            }

        }else{
            once_event_parried = false;
        }

        if (this.transform.position.y <= -30)
        {
            HP--;
        }
    }


    public void Attacked(float Attacked, Vector2 KnockPower)
    {
        if(!AttackedPermit){
            return;
        }
        anim.SetTrigger(DamageAnimationName);
        Damage = true;
        Blinking = true;
        HP -= Attacked;
        AttackedEvent.Invoke();
        Vector2 KnockedPower = new Vector2(this.transform.localScale.x * -1 * KnockPower.x - (KnockPower.x * KnockedPowerDefense.x), KnockPower.y - (KnockPower.y * KnockedPowerDefense.y));
        hit_effect_active_script.ActiveOn();
        // 5 - (5 * 0.1f);
        rigid.velocity = KnockedPower;
        AttackedPermit = false;
        StartCoroutine(AttackedPermitModeChange(true, AttackedPermitTime));
    }

    public void Deaded(float destroy_time)
    {
        Debug.Log("----------DEADED-------------");
        anim.enabled = false;
        this.enabled = false;
        Destroy(this.gameObject, destroy_time);
    }

    public AttackParameterKey AttackParameterKeyFindByName(string name){
        foreach(AttackParameterKey param_key in Attack_Parameter.Keys){
            if(name == param_key.AttackAnimationName){
                return param_key;
            }
        }
        return null;
    }

    private IEnumerator BlinkingChange(float time){
        tweener = this.gameObject.GetComponent<SpriteRenderer>().DOFade(0.5f, 0.07f).SetLink(this.gameObject).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo);
        yield return new WaitForSeconds(time);
        tweener.Kill();
        tweener = this.gameObject.GetComponent<SpriteRenderer>().DOFade(1, 0f).SetLink(this.gameObject).SetEase(Ease.Linear);
        Blinking = false;
    }

    IEnumerator MoveTrue(){
        yield return new WaitForSeconds(0.5f);
        chase_to_player.WalkMode = true;
    }
    private IEnumerator AttackedPermitModeChange(bool change, float time){
        yield return new WaitForSeconds(time);
        AttackedPermit = change;
        rigid.velocity = Vector2.zero;
    }
}