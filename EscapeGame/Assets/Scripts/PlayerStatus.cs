using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
using UnityEngine.Events;
using Sirenix.OdinInspector;
public class PlayerStatus : SerializedMonoBehaviour
{
    public Image ImageHPInto;
    public Image ImageSpecialInto;
    public Image ImageSteminaInto;
    public float HP;
    public float MaxHP;
    public float Attack;
    public float BigAttackPower;
    public float DownAttack;
    public float AttackUp;

    [Header("スペシャル攻撃のゲージたち")]
    public float SpecialAttackIncreaseTime;
    public float SpecialAttackIncreaseTimeForIncreaseGeji;
    public float SpecialAttackDecreaseTime;
    public float SpecialAttackDecreaseTimeForDecreaseGeji;
    public float SpecialAttackRange;

    [Header("スタミナゲージたち")]
    public float StaminaIncreaseTime;
    public float MaxStemina;
    public float SteminaRange;
    public float SteminaIncreaseRange;
    public bool PermitSteminaIncreaseMode = true;
    public float PermitSteminaIncreaseModeChangeTime = 1;
    private float PermitSteminaIncreaseModeChangeTimeNow = 0;
    public UnityEvent DeathEvent;
    public UnityEvent AttackedEvent;

    public bool Death;
    public bool BlockMode;
    public bool AttackedPermit = true;

    public Vector2 KnockPower;
    Animator anim;
    Rigidbody2D rigid;
    public bool animation_mode = false;
    public bool Attacked_mode;

    public bool AttackedThrough;

    private PlayerProController player_controller_script;

    private CameraShakeScript camera_shake_script;
    private GameControllerScript game_controller_script;
    private GameObject GardSoundObject;
    private GameObject AttackedSoundObject;
    private GameObject DeadSoundObject;
    private GameObject GameController;
    float timeSeconds = 2f;
    AudioPlayScript audio_play_script;
    public bool SpecialAttackMode = false;
    public bool SpecialAttackPermit = true;

    public float InitAttack;
    private Vector2 KnockPower_hi = Vector2.zero;

    public bool DeadEvent = true;
    public float Defense;
    public bool BlockDefenseHere;
    public float DeadTransformPositionY;
    public bool Bullet;

    public float Speed;


    public bool NextAttackedNone;

    public GameObject[] AttackColiders;
    public GameObject DownAttackCollider;
    public Animator UseEffectAnim;
    private bool UseEffectAnimOnce;
    public Vector2 DownAttackKnockPower;
    private HitEffectActiveScript hit_effect_active_script;

    public bool GardParryAnimationMode;

    public AudioSource GardSource;

    public GameObject GardObject;

    public bool Permit = true;
    [HideInInspector]
    public bool RollPermit = true;
    [HideInInspector]
    public bool GardAttackedMode = false;
    private float ProgressTime;
    private GardObjectColliderScript gard_collider_script;
    private StageControllerScript stage_controller_script;
    private bool time_scale_mode = false;
    public float AttackedWaitTime = 0f;
    private float AttackedProgressTimeNow = 0;
    private float time_scale_now;
    private float stemina_increase_time_now;
    private CharactorMovePermit my_move_permit;
    private SteminaValueSet stemina_value_set;
    private CharactorMovePermit charactor_move_permit;
    private DoClimbScript DoClimbScript;
    private float WaitAnimationTimeHurt = 0;
    private float ItemUsedEffectMeasureTimeNow = 0;
    private bool ItemUsedEffectStart;
    private string ItemUsedEffectName = "";
    [Button]
    void AttackedGOGO(float Attacked, Vector2 te){
        this.Attacked(Attacked, te);
    }

    // Start is called before the first frame update
    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        DoClimbScript = this.gameObject.GetComponent<DoClimbScript>();
        WaitAnimationTimeHurt = AnimatorPlus.GetAnimationClipLength(anim, "Hurt");

        player_controller_script = this.gameObject.GetComponent<PlayerProController>();
        charactor_move_permit = this.gameObject.GetComponent<CharactorMovePermit>();
        GameController = GameObject.FindWithTag("GameController");
        game_controller_script = GameController.GetComponent<GameControllerScript>();
        GardSoundObject = game_controller_script.GardSoundObject;
        AttackedSoundObject = game_controller_script.AttackedSoundObject;
        DeadSoundObject = game_controller_script.DeadSoundObject;
        my_move_permit = this.gameObject.GetComponent<CharactorMovePermit>();
        stemina_value_set = this.gameObject.GetComponent<SteminaValueSet>();
        stage_controller_script = GameObject.FindWithTag("StageController").GetComponent<StageControllerScript>();
        if(Camera.main != null){
            camera_shake_script = Camera.main.GetComponent<CameraShakeScript>();
        }
        InitAttack = Attack;
        hit_effect_active_script = this.gameObject.GetComponent<HitEffectActiveScript>();
        ImageHPInto = game_controller_script.ImageHPInto;
        ImageSpecialInto = game_controller_script.ImageSpecialInto;
        ImageSteminaInto = game_controller_script.ImageSteminaInto;
        SpecialAttackRange = 100;
        
        // DeathEvent.AddListener(() => {
        //     anim.SetBool("Run", false);

        // });
        
        if(GardObject != null){
            gard_collider_script = GardObject.GetComponent<GardObjectColliderScript>();
        }
        foreach(GameObject collider_event in AttackColiders){
            AttackColliderEvent attack_collider_event_script = collider_event.GetComponent<AttackColliderEvent>();
            attack_collider_event_script.Attack = Attack;
            attack_collider_event_script.KnockPower = KnockPower;
        }
        AttackColliderEvent DownAttackColliderEvent = DownAttackCollider.GetComponent<AttackColliderEvent>();
        DownAttackColliderEvent.Attack = DownAttack;
        DownAttackColliderEvent.KnockPower = DownAttackKnockPower;
        MaxHP = HP;


    }

    // Update is called once per frame
    void Update()
    {
        if(GardSoundObject == null)
        {
            GardSoundObject = game_controller_script.GardSoundObject;
        }
        if(AttackedSoundObject == null)
        {
            AttackedSoundObject = game_controller_script.AttackedSoundObject;
        }
        if(DeadSoundObject == null)
        {
            DeadSoundObject = game_controller_script.DeadSoundObject;
        }
        if(ImageHPInto == null)
        {
            ImageHPInto = game_controller_script.ImageHPInto;
        }
        //if (Camera.main.gameObject.activeSelf)
        //{
        //    if (Camera.main == null){

        //        camera_shake_script = Camera.main.GetComponent<CameraShakeScript>();
        //    }
        //}
        if(player_controller_script == null){
            player_controller_script = this.gameObject.GetComponent<PlayerProController>();
        }
        if(time_scale_mode){
            time_scale_now += Time.unscaledDeltaTime;
            if(time_scale_now > 0.2f){
                Time.timeScale = 1;
                time_scale_mode = false;
            }
        }else{
            time_scale_now = 0;
        }
        if(GardObject != null){
            if(!GardObject.activeSelf && gard_collider_script != null){
                gard_collider_script.TargetColliderObject = null;
            }
        }
        float timeNow = Time.deltaTime;
        // ImageHPInto.fillAmount = HP / 100.0f;
        if(ImageSpecialInto != null){
            ImageSpecialInto.DOFillAmount(SpecialAttackRange / 100.0f, 0.1f).SetEase(Ease.Linear).SetLink(this.gameObject).SetUpdate(true);
        }
        if(ImageHPInto != null){
            ImageHPInto.DOFillAmount(HP / MaxHP, 0.1f).SetEase(Ease.Linear).SetLink(this.gameObject).SetUpdate(true);
        }
        if(ImageSteminaInto != null){
            ImageSteminaInto.DOFillAmount(SteminaRange / MaxStemina, 0.1f).SetEase(Ease.Linear).SetLink(this.gameObject).SetUpdate(true);
        }
        if(Attacked_mode){
            AttackedProgressTimeNow += Time.deltaTime;
            rigid.velocity = Vector2.zero;
            if(AttackedProgressTimeNow > WaitAnimationTimeHurt + 0.2f){
                my_move_permit.MoveGO();
                Attacked_mode = false;
                AttackedThrough = false;
                AttackedProgressTimeNow = 0;
            }
        }
        if (HP > 0)
        {
            if(this.transform.position.y < DeadTransformPositionY)
            {
                charactor_move_permit.StopGO();
                Attacked(HP, new Vector2(0,0));
            }
        }
        stemina_increase_time_now += Time.deltaTime;
        if(!PermitSteminaIncreaseMode){
            PermitSteminaIncreaseModeChangeTimeNow += Time.deltaTime;
            if(PermitSteminaIncreaseModeChangeTimeNow > PermitSteminaIncreaseModeChangeTime){
                PermitSteminaIncreaseMode = true;
                PermitSteminaIncreaseModeChangeTimeNow = 0;
            }
        }
        if(stemina_increase_time_now > StaminaIncreaseTime && PermitSteminaIncreaseMode){
            SteminaRangeSet(SteminaIncreaseRange);
            stemina_increase_time_now = 0;
        }
        if(HP <= 0)
        {
            if (!Death)
            {
                Debug.Log("------------SINDAAAAAAAAAAaa-------------------");
                audio_play_script = DeadSoundObject.GetComponent<AudioPlayScript>();
                Death = true;
                DeathEvent.Invoke();
                audio_play_script.AudioPlay(0f);
                if(DeadEvent){
                    StartCoroutine(SceneMoveTimeWait(1.5f));
                }
                anim.SetTrigger("Death");
            }
            my_move_permit.Stop.Invoke();
        }
        if (ItemUsedEffectStart)
        {
            ItemUsedEffectMeasureTimeNow += Time.deltaTime;
            charactor_move_permit.StopGO();
            if (UseEffectAnimOnce == false)
            {
                UseEffectAnim.Play(ItemUsedEffectName);
                UseEffectAnimOnce = true;
            }
            if (ItemUsedEffectMeasureTimeNow > AnimatorPlus.GetAnimationClipLength(UseEffectAnim, ItemUsedEffectName))
            {
                charactor_move_permit.MoveGO();
                ItemUsedEffectMeasureTimeNow = 0;
                UseEffectAnim.gameObject.SetActive(false);
                UseEffectAnimOnce = false;
                ItemUsedEffectStart = false;
            }
        }
        // if (player_controller_script.Dead || player_move_script.RollMode)
        // {
        //     return;
        // }
    }

    void FixedUpdate()
    {

    }
    public void GardAttacked(float Vector, float Power)
    {
        if (Death)
        {
            return;
        }
        GardAttackedMode = true;
        StartCoroutine(camera_shake_script.Shake(0.1f, 0.3f));
        
        if(!GardParryAnimationMode){
            SteminaRangeSet(stemina_value_set.stemina_value["GardAttacked"] - Power);
        }
        if(GardParryAnimationMode && !player_controller_script.GardParryAnimationEnd){
            //パリィしたら、
            Debug.Log("パリィー--------------------------してる？");
            SteminaRangeSet(stemina_value_set.stemina_value["GardParry"]);
            hit_effect_active_script.GardParryOn();
            GardSource.Play();

            if(Time.timeScale == 1){
                time_scale_mode = true;
                GardParryTargetControl();
                Time.timeScale = 0f;
            }
        }else if(!GardParryAnimationMode && !player_controller_script.GardParryAnimationEnd){
        }
        
        hit_effect_active_script.ActiveGardOn();
        audio_play_script = GardSoundObject.GetComponent<AudioPlayScript>();
        
        audio_play_script.AudioPlay(0.5f);
        NextAttackedNone = true;
    }

    public bool StatusSet(Dictionary<string, float> status){
        foreach(KeyValuePair<string, float> stat in status){
            string paramName = stat.Key;
            if(stat.Value > 0){
                if(paramName == "Defense"){
                    this.Defense = stat.Value;
                    UseEffectAnim.gameObject.SetActive(true);
                    ItemUsedEffectStart = true;
                    ItemUsedEffectName = "Defense";
                    return true;
                }else if(paramName == "Attack"){
                    this.Attack = stat.Value;
                    UseEffectAnim.gameObject.SetActive(true);

                    ItemUsedEffectStart = true;
                    ItemUsedEffectName = "Attack";
                    return true;
                }else if(paramName == "HP"){
                    if(this.HP > 0){
                        if (stat.Value > 100){
                            UseEffectAnim.gameObject.SetActive(true);
                            ItemUsedEffectStart = true;
                            ItemUsedEffectName = "HpUp_1";
                            this.HP = 100.0f;
                            return false;
                        }else{
                            this.HP = stat.Value;
                            UseEffectAnim.gameObject.SetActive(true);
                            ItemUsedEffectStart = true;
                            ItemUsedEffectName = "HpUp_1";
                            return true;
                        }
                        
                    }
                }
            }
        }
        return false;
    }

    public void Attacked(float down, Vector2 KnockPower)
    {
        if(!AttackedPermit){
            return;
        }
        if(!NextAttackedNone){

            //anim.SetBool("IdleBlock", false);
            StartCoroutine(TimeWaitAttacked(down, KnockPower));
        }
        
        if(NextAttackedNone){
            NextAttackedNone = false;
        }
    }


    private void GardParryTargetControl(){
        GameObject TargetObject = gard_collider_script.TargetColliderObject;
        TargetObject.GetComponent<SpriteRenderer>().color = Color.red;
        BossStatus boss_status = TargetObject.GetComponent<BossStatus>();
        EnemyStatus enemy_status = TargetObject.GetComponent<EnemyStatus>();
        Animator target_anim = TargetObject.GetComponent<Animator>();
        if(boss_status != null){
            boss_status.ParriedStartEvent.Invoke();
        }else if(enemy_status != null){
            enemy_status.ParriedStartEvent.Invoke();
        }
    }
    

    public IEnumerator TimeWaitAttacked(float down, Vector2 KnockPower){
        yield return null;
        AttackedThrough = true;
        
        if(NextAttackedNone){
            yield break;
        }
        if (Death)
        {
            yield break;
        }
        hit_effect_active_script.ActiveOn();
        BlockMode = false;
        player_controller_script.BlockPermit = false;
        player_controller_script.GardUp();
        HP -= (down);
        my_move_permit.StopGO();
        Attacked_mode = true;
        if (!animation_mode)
        {
            audio_play_script = AttackedSoundObject.GetComponent<AudioPlayScript>();
            if(!player_controller_script.AttackDownNow){
                animation_mode = true;
                if (!DoClimbScript.WallOn && !DoClimbScript.IsHitOnWall && !DoClimbScript.ClimbUpMode)
                {
                    anim.SetTrigger("Hurt");
                }
            }

            StartCoroutine(AnimationTimeChange());
            rigid.AddForce(new Vector2(-1 * this.transform.localScale.x * KnockPower.x, KnockPower.y));
        }
        
        
        AttackedEvent.Invoke();
        yield return null;
        player_controller_script.BlockPermit = true;
    }

    public bool SteminaCheck(float stemina){
        if(SteminaRange - Mathf.Abs(stemina) > 0){
            return true;
        }else{
            return false;
        }
    }
    public void SteminaRangeSet(float stemina){
        SteminaRange = Mathf.Clamp(SteminaRange + stemina, 0, MaxStemina);
        PermitSteminaIncreaseModeChangeTimeNow = 0;
        if(stemina < 0){
            PermitSteminaIncreaseMode = false;
        }
    }

    public IEnumerator AnimationTimeChange()
    {
        yield return new WaitForSeconds(0.2f);
        animation_mode = false;
        yield return null;
    }

    IEnumerator SceneMoveTimeWait(float Time)
    {
        yield return new WaitForSeconds(Time);
        SceneManager.LoadScene("GameOver");
    }
}
