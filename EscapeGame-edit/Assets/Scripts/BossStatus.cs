using System.Globalization;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using DG.Tweening;
using Sirenix.OdinInspector;
public class BossStatus : SerializedMonoBehaviour
{
    Animator anim;
    Rigidbody2D rigid;
    public float HP;
    public float Attack;

    public Vector2 KnockPower;

    public Vector2 KnockPowerDefense = new Vector2(0.5f, 0.5f);

    public GameObject[] AttackColliders;
    public Image HpImageInto;
    public bool Damage = false;
    
    public float DestroyWaitTime;

    public string HurtAnimationName = "Hurt";

    public string DeadAnimationName = "Death"; 

    bool once = false;

    public bool AttackedPermit = true;

    public bool AttackedMode;


    public UnityEvent unity_events_attacked;

    public  float AttackedPermitTime = 0.5f;

    [HideInInspector]
    public float AttackedPermitTimeInit;

    public float ChangeAttackedModeTime = 0.8f;

    public bool Blinking;
    Tweener tweener;

    HitEffectActiveScript hit_effect_active_script;

    public bool Death = false;

    public UnityEvent UpdateHPDeathEvent;

    public UnityEvent ParriedStartEvent;

    public UnityEvent ParriedEndEvent;

    public float ParriedPermitTime = 4;

    public float ParriedPermitTimeNow = 0;

    private bool ParriedEventStart = false;
    private BossControllerEvent boss_controller_event;
    private GameObject BossControllerObject;
    private float animInitSpeed = 0;
    Vector2 FixedLocalScaleValue;

    public string ParriedAnimationString = "Idle";

    public float MaxHP = 100;

    public AudioClip DeathClip;

    AudioSource audio_source;
    // Start is called before the first frame update
    void Start()
    {
        foreach(GameObject AttackCollider in AttackColliders){
            AttackColliderEvent attack_collider_event = AttackCollider.GetComponent<AttackColliderEvent>();
            attack_collider_event.KnockPower = this.KnockPower;
            attack_collider_event.Attack = this.Attack;
        }
        MaxHP = HP;
        audio_source = this.gameObject.GetComponent<AudioSource>();
        AttackedPermitTimeInit = AttackedPermitTime;
        anim = this.gameObject.GetComponent<Animator>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        BossControllerObject = GameObject.FindWithTag("BossController");
        if(BossControllerObject != null){
            boss_controller_event = BossControllerObject.GetComponent<BossControllerEvent>();
        }
        animInitSpeed = anim.speed;
        hit_effect_active_script = this.gameObject.GetComponent<HitEffectActiveScript>();
        ParriedStartEvent.AddListener(() => {
            anim.Play(ParriedAnimationString, 0, 0);
            FixedLocalScaleValue = this.transform.localScale;
            rigid.velocity = Vector2.zero;

            ParriedEventStart = true;
        });
    }

    // Update is called once per frame
    void Update()
    {
        if(HP <= 0){
            Dead();
            UpdateHPDeathEvent.Invoke();
            // boss_controller_event.BossDeathEventInvoke();
            Death = true;
        }
        if(Death){
            rigid.velocity = Vector2.zero;
            if(audio_source != null && DeathClip != null){
                audio_source.PlayOneShot(DeathClip);
            }
        }
        if(Blinking){
            // StartCoroutine(BlinkingChange(AttackedPermitTime));
            Blinking = false;
        }

        if(ParriedEventStart){
            AttackedPermitTime = 0;
            ParriedPermitTimeNow += Time.deltaTime;
            this.transform.localScale = FixedLocalScaleValue;
            if(ParriedPermitTimeNow > ParriedPermitTime){
                //パリィされて、動けない時間が終わったとき！
                ParriedEndEvent.Invoke();
                AttackedPermitTime = AttackedPermitTimeInit;
                ParriedPermitTimeNow = 0;
                ParriedEventStart = false;
            }

        }

    }
    public void Dead()
    {
        anim.SetTrigger(DeadAnimationName);


        this.gameObject.tag = "Untagged";
    }
    public void Deaded(float destroy_time)
    {
        Debug.Log("----------DEADED-------------");
        anim.enabled = false;
        this.enabled = false;
        Destroy(this.gameObject, destroy_time);
    }

    public void Attacked(float Attacked, Vector2 KnockPower){
        if(!AttackedPermit){
            return;
        }
        unity_events_attacked.Invoke();
        hit_effect_active_script.ActiveOn();
        Vector2 KnockedPower = new Vector2(this.transform.localScale.x * -1 * KnockPower.x - (KnockPower.x * KnockPowerDefense.x), 
                                            KnockPower.y - (KnockPower.y * KnockPowerDefense.y));
        Debug.Log("KnockedPower--ppwer-------" + KnockedPower);
        if(!ParriedEventStart){
            rigid.velocity = (KnockedPower);
        }
        AttackedMode = true;

        float Damage = Attacked;
        HP -= Damage;


        if(HpImageInto != null){
            HpImageInto.fillAmount = HP / MaxHP;
        }

        Blinking = true;

        anim.SetTrigger(HurtAnimationName);
        StartCoroutine(AttackedModeChange(false, ChangeAttackedModeTime));
        AttackedPermit = false;
        StartCoroutine(AttackedPermitModeChange(true, AttackedPermitTime));
    }

    private IEnumerator AttackedModeChange(bool change, float time){
        yield return new WaitForSeconds(time);
        AttackedMode = change;
    }

    private IEnumerator BlinkingChange(float time){
        tweener = this.gameObject.GetComponent<SpriteRenderer>().DOFade(0.5f, 0.07f).SetEase(Ease.Linear).SetLink(this.gameObject).SetLoops(-1, LoopType.Yoyo);
        yield return new WaitForSeconds(time);
        tweener.Kill();
        tweener = this.gameObject.GetComponent<SpriteRenderer>().DOFade(1, 0f).SetEase(Ease.Linear).SetLink(this.gameObject);
        Blinking = false;
    }

    private IEnumerator AttackedPermitModeChange(bool change, float time){
        yield return new WaitForSeconds(time);
        AttackedPermit = change;
    }
}
