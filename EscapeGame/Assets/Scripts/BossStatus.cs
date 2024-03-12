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
    public class LongAttackObjectStatus
    {
        public GameObject LongAttackObject;
        public float AttackPower;
    }
    private Animator anim;
    private Rigidbody2D rigid;
    public float HP;
    public float Attack;
    public float Defense = 0;

    public Image HpImageIntoRed;
    public Image HpImageIntoYellow;
    public bool Damage = false;
    
    public float DestroyWaitTime;

    public string HurtAnimationName = "Hurt";

    public string DeadAnimationName = "Death"; 

    public bool AttackedPermit = true;
    public bool AttackedMode;
    public bool AttackEnd = true;
    public UnityEvent unity_events_attacked;


    public float ChangeAttackedModeTime = 0.8f;


    HitEffectActiveScript hit_effect_active_script;

    public bool Death = false;
    public UnityEvent FinishedAnimAfterDeaded;
    public UnityEvent UpdateHPDeathEvent;

    private BossControllerEvent boss_controller_event;
    private GameObject BossControllerObject;
    [Header("攻撃アニメーションによって攻撃力を変える")]
    public bool AttackAmountChangeByAttackAnimationNameMode = false;
    [ShowIf("AttackAmountChangeByAttackAnimationNameMode", true)]
    public Dictionary<string, float> AttackAnimationNameAndAttackAmount;
    [HideInInspector]
    public string AttackNowAnimationName;

    private bool AttackNowAnimation;
    public bool LongAttackIsExists;
    [ShowIf("LongAttackIsExists")]
    public Dictionary<string,LongAttackObjectStatus> long_attack_object_status = new Dictionary<string, LongAttackObjectStatus>(); 
    public float MaxHP = 100;

    public AudioClip DeathClip;

    AudioSource audio_source;
    public bool AttackPermit = true;
    private CharactorMovePermit charactor_move_permit;
    // Start is called before the first frame update
    void Start()
    {

        MaxHP = HP;
        audio_source = this.gameObject.GetComponent<AudioSource>();
        anim = this.gameObject.GetComponent<Animator>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        charactor_move_permit = this.gameObject.GetComponent<CharactorMovePermit>();
        BossControllerObject = GameObject.FindWithTag("BossController");
        boss_controller_event = BossControllerObject.GetComponent<BossControllerEvent>();
        hit_effect_active_script = this.gameObject.GetComponent<HitEffectActiveScript>();

    }

    // Update is called once per frame
    void Update()
    {
        if(HP <= 0){
            if (!Death)
            {
                anim.SetBool("Death", true);
                this.gameObject.tag = "Untagged";
            }
            UpdateHPDeathEvent.Invoke();
            Death = true;
        }
        if (!this.AttackEnd && this.AttackAmountChangeByAttackAnimationNameMode)
        {
            this.Attack = AttackAnimationNameAndAttackAmount[AttackNowAnimationName];
        }
        if(Death){
            rigid.velocity = Vector2.zero;
            if(audio_source != null && DeathClip != null){
                audio_source.PlayOneShot(DeathClip);
            }
        }

    }
    public void DestroyAfterDeaded(float destroy_time)
    {
        //アニメーションから操作
        anim.enabled = false;
        this.enabled = false;
        FinishedAnimAfterDeaded.Invoke();
        Destroy(this.gameObject, destroy_time);
    }

    public void Attacked(float Attacked){
        if(!AttackedPermit || AttackedMode){
            return;
        }
        unity_events_attacked.Invoke();
        hit_effect_active_script.ActiveOn();
        AttackedMode = true;

        float Damage = Attacked - Defense;
        HP -= Damage;


        if(HpImageIntoRed != null){
            HpImageIntoRed.fillAmount = HP / MaxHP;
            HpImageIntoRed.DOFillAmount(HP / MaxHP, 0.1f).SetLink(this.gameObject).SetUpdate(true).SetEase(Ease.Linear);
            HpImageIntoYellow.DOFillAmount(HP / MaxHP, 0.8f).SetLink(this.gameObject).SetUpdate(true).SetEase(Ease.Linear);
        }


        anim.SetTrigger(HurtAnimationName);
        StartCoroutine(AttackedModeChange(false, ChangeAttackedModeTime));
    }

    private IEnumerator AttackedModeChange(bool change, float time){
        yield return new WaitForSeconds(time);
        AttackedMode = change;
    }

}
