using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.InputSystem;
public class PlayerProController : MonoBehaviour
{
    [SerializeField]
    public List<string> AttackNamesOrder = new List<string>();
    public List<string> AttackNamesOrderOnFly = new List<string>();
    private bool Attack1 = false;
    private bool Attack2 = false;
    private bool Attack3 = false;
    private bool AttackUp1 = false;
    private bool AttackUp2 = false;
    private bool Attack3End = false;
    private bool OnWindPower;
    private bool GardOnOnce = false;
    public float AttackDownSpeed = 3f;
    private int AttackNowCount;
    private int AttackNowOnFlyCount;
    private float TimeFromAttackLeftNow;
    private bool TimeFromAttack;
    public bool AttackEnd = true;
    public float AttackDownEndWhileTime;
    public AudioSource AttackDownAudioSource; 

    private bool block_up;
    private Animator anim;
    public float AttackStartCanTime;
    private GameObject AttackSoundObject;
    private GameObject GardSoundObject;
    public GameObject GardObject;
    public GameObject PlayerTeleporrtingObject;
    private GameObject GameController;

    private GameControllerScript game_controller_script;
    private BigAttackOrStoreChangeAudioPlay big_attack_or_store_audio;
    private EffectManager effect_manager;
    private SteminaValueSet stemina_value_set;
    public AudioPlayScript big_attack_or_store_audio_play_script;

    private float attack_down_object_anim_time;
    private bool AttackDownOnce = false;
    public KeyCode AttackKey;
    public KeyCode GardKey;
    public KeyCode SpecialAttackKey;
    public KeyCode AttackDownKey;
    public KeyCode GardParryKey;
    private SoundChnageAttack SoundChangeAttack;


    [Header("攻撃コライダー一覧")]
    public GameObject Attack1ColliderObject;
    public GameObject Attack2ColliderObject;
    public GameObject Attack3ColliderObject;
    public GameObject AttackDownColliderObject;
    public GameObject AttackUpColliderObject;
    public GameObject AttackUp2ColliderObject;

    public float ShakingCameraPowerByAttacking;

    private PlayerStatus player_status;
    private float AttackDownEndAfterWaitTimeNow;
    public float GardParryAfterWaitTime = 1;
    private float GardParryAfterWaitTimeNow;
    public bool BlockPermit = true;
    public bool AttackPermit = true;
    public bool PermitAll = true;
    public bool StorePermit = true;
    private bool once = false;
    private bool once_audio_play_bigAttack;
    private Animator AttackDownObjectAnim;
    public Color32 Myinitcolor;
    public Color32 SpecialAttackMyColor;
    public GameObject StoreAttackCreatePosition;
    public GameObject StoreAttackCreatePrefab;

    private PlayerProMove player_move_script;
    
    [Header("時間を測るよう")]
    public float time_now_big_attack = 0;
    private float time_attack_now = 0;

    [Header("時間を指定")]
    public float StoreSpecialBigAttackTimePermit;

    private bool OnceAttackMagicAreaEffect;
    private float time_store_now_go;

    private Rigidbody2D rigid;

    private GroundCheckScript ground_check_script;

    private AttackColliderGetScript attack_collider_get;

    private GardParryControllerScript gard_parry_controller;

    private AnimatorSpeedChange animator_spped_change_script;

    private CameraShakeScript camera_shake_script;

    private AnimationNameManagerPlayerPro animation_name_manager_player;
    
    private CharactorMovePermit charactor_move_permit;

    private ChaseCameraToPlayer chase_camera_to_player;
    private DoClimbScript do_climb_player;

    private bool AwakingNow;

    private bool BlockOnce = false;
    private float AttackDownObjectColOnTimeNow = 0;
    private bool AttackDownStartOnce = false;
    public bool BlockStart_Mode;


    private float DefaultGravityScale;
    
    public bool GardParryMode = false;

    public bool GardParryAnimationEnd = true;

    public float NextSlideTimePermit = 1;


    private bool ParryOnce = false;

    public GameObject Ground;

    private bool attack_end_once = false;
    private float AdmitMovementPlayerFromAttackDownEndTimeNow;
    float AttackPermitMoveNow;
    [HideInInspector]
    public bool AttackDownNow;

    [HideInInspector]
    public bool ParryPermit = true;
    [HideInInspector]
    public bool ParryMomentPermit = true;
    private bool AttackMovePermit;



    [HideInInspector]
    public float NowSlidePermitTime = 0;

    private bool BlockOnceEvent = false;
    private bool AttackDownEndAfterOnceMode = false;
    private GameObject Maincamera;
    private CameraExpansion camera_expansion;
    private bool once_attack;
    private bool attack_down_animation_end_once = false;
    private Tweener tweener;
    private SoundsController AttackDownSoundsController;
    private float GardAttackedModeToFalseTimeNow = 0f;
    private PlayerInput player_input;
    private InputAction attack_action;
    private InputAction gard_action;

    private float GardAnimationEndTimeNow;
    // Start is called before the first frame update

    void Start()
    {
        anim = GetComponent<Animator>();
        Maincamera = Camera.main.gameObject;
        camera_expansion = Maincamera.GetComponent<CameraExpansion>();
        player_status = this.gameObject.GetComponent<PlayerStatus>();
        chase_camera_to_player = Maincamera.GetComponent<ChaseCameraToPlayer>();

        Attack1ColliderObject = player_status.AttackColiders[0];
        Attack2ColliderObject = player_status.AttackColiders[1];
        Attack3ColliderObject = player_status.AttackColiders[2];
        AttackDownObjectAnim = AttackDownColliderObject.GetComponent<Animator>();
        charactor_move_permit = this.gameObject.GetComponent<CharactorMovePermit>();
        animation_name_manager_player = this.gameObject.GetComponent<AnimationNameManagerPlayerPro>();
        stemina_value_set = this.gameObject.GetComponent<SteminaValueSet>();

        Debug.Log("PlayerTags: " + GameObject.FindGameObjectsWithTag("Player").Length);
        gard_parry_controller = this.gameObject.GetComponent<GardParryControllerScript>();
        do_climb_player = this.gameObject.GetComponent<DoClimbScript>();
        attack_down_object_anim_time = AnimatorPlus.GetAnimationClipLength(AttackDownObjectAnim, "AttackDownWave") + 0.1f;

        NowSlidePermitTime = NextSlideTimePermit;

        GameController = GameObject.FindWithTag("GameController");
        
        game_controller_script = GameController.GetComponent<GameControllerScript>();
        
        AttackSoundObject = game_controller_script.AttackSoundObject;
        GardSoundObject = game_controller_script.GardSoundObject;

        SoundChangeAttack = AttackSoundObject.GetComponent<SoundChnageAttack>();
        AttackDownSoundsController = AttackDownColliderObject.GetComponent<SoundsController>();


        Myinitcolor = this.gameObject.GetComponent<SpriteRenderer>().color;
        player_move_script = this.gameObject.GetComponent<PlayerProMove>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();

        attack_collider_get = this.gameObject.GetComponent<AttackColliderGetScript>();

        big_attack_or_store_audio = game_controller_script.BigAttackOrStoreChangeAudioObject.GetComponent<BigAttackOrStoreChangeAudioPlay>();
        big_attack_or_store_audio_play_script = big_attack_or_store_audio.GetComponent<AudioPlayScript>();
        
        if(Camera.main != null){
            camera_shake_script = Camera.main.GetComponent<CameraShakeScript>();
        }
        DefaultGravityScale = rigid.gravityScale;
        animator_spped_change_script = this.gameObject.GetComponent<AnimatorSpeedChange>();
        ground_check_script = Ground.GetComponent<GroundCheckScript>();
        effect_manager = this.gameObject.GetComponent<EffectManager>();
        player_input = GameController.GetComponent<PlayerInput>();
        attack_action = player_input.currentActionMap["Attack"];
        gard_action = player_input.currentActionMap["Gard"];
    }

    // Update is called once per frame
    void Update()
    {
        foreach(GameObject attack_coli in player_status.AttackColiders){
            AttackColliderEvent attack_coli_event = attack_coli.GetComponent<AttackColliderEvent>();
            attack_coli_event.AwakingMode = AwakingNow;
        }

        if (player_move_script.RollMode)
        {
            ResetAttacks();
            return;
        }

        rigid.WakeUp();
        if (player_status.Death)
        {
            AttackPermit = false;
            ResetAttacks();
            if(animation_name_manager_player.move_animation_mode == AnimationNameManagerPlayerPro.MoveAnimationMode.Int){
                anim.SetInteger(animation_name_manager_player.MoveAnimationKeyName, 0);
            }else{
                anim.SetBool(animation_name_manager_player.MoveAnimationKeyName, false);
            }
            anim.SetBool(animation_name_manager_player.JumpAnimationName, false);
            return;
        }
        if (!PermitAll)
        {
            
            if(animation_name_manager_player.move_animation_mode == AnimationNameManagerPlayerPro.MoveAnimationMode.Int){
                anim.SetInteger(animation_name_manager_player.MoveAnimationKeyName, 0);
            }else{
                anim.SetBool(animation_name_manager_player.MoveAnimationKeyName, false);
            }


            return;
        }


        if(!player_status.BlockMode){
           if (attack_action.WasPressedThisFrame() && gard_action.WasPressedThisFrame())
            {
                return;
            }
        }
        if (!ParryMomentPermit)
        {
            GardParryAfterWaitTimeNow += Time.deltaTime;
            if (GardParryAfterWaitTime < GardParryAfterWaitTimeNow)
            {
                ParryMomentPermit = true;
                GardParryAfterWaitTimeNow = 0;
            }
        }
        if (player_input.currentActionMap["Parry"].triggered)
        {
            Debug.Log("Parry");

            if (GardParryAnimationEnd && ParryPermit && ParryMomentPermit)
            {
                ResetAttacks();
                GardObject.SetActive(true);
                anim.SetTrigger(animation_name_manager_player.ParryName);
                AttackPermit = false;
                GardParryAnimationEnd = false;
                GardParryMode = true;
                rigid.velocity = Vector2.zero;
                player_move_script.enabled = false;
            }
            //ブロックしてたら
            //player_move_script.PermitMove = false;
            //if (!BlockOnceEvent)
            //{
            //    rigid.velocity = Vector2.zero;
            //    BlockOnceEvent = true;
            //}


        }
        if (AttackEnd){
            if(!ground_check_script.Ground){
                if(player_move_script.y < 0 && attack_action.WasPressedThisFrame() && !AttackDownNow){
                    //地面に接していない　かつ 落下攻撃キーをおしたら
                    if(!AttackDownStartOnce){
                        anim.SetBool("AttackDownEnd", false);
                        player_move_script.PermitXMove = false;
                        player_move_script.PermitMove = false;
                        do_climb_player.HeadCheckScript.gameObject.SetActive(false);
                        anim.SetTrigger("AttackDownStart");
                        rigid.velocity = new Vector2(0, -AttackDownSpeed);
                        AttackDownStartOnce = true;
                        AttackDownAudioSource.PlayOneShot(AttackDownSoundsController.audios["AttackDown"]);
                        BlockPermit = false;
                        AttackPermit = false;
                    }
                    AttackDownOnce = false;
                    AttackDownNow = true;
                    anim.SetBool("AttackDown", true);
                }
            }
        }

        if(AttackDownNow){
            AttackDownObjectColOnTimeNow += Time.deltaTime;
            if(attack_down_object_anim_time < AttackDownObjectColOnTimeNow){
                //アニメーション終了時
                AttackDownColliderObject.SetActive(false);
            }
            AttackDownEndAfterOnceMode = false;
        }else{
            AttackDownEndAfterWaitTimeNow += Time.deltaTime;
            if(AttackDownEndAfterWaitTimeNow > AnimatorPlus.GetAnimationClipLength(anim, "AttackDownEnd")){
                if(!AttackDownEndAfterOnceMode){
                    attack_down_animation_end_once = false;
                    player_move_script.PermitMove = true;
                    player_move_script.PermitXMove = true;
                    BlockPermit = true;
                    AttackPermit = true;
                    AttackDownEndAfterOnceMode = true;
                }

            }
        }
        if(ground_check_script.Ground && AttackDownNow){
            //落下攻撃中でかつ地面に接したら 
            anim.SetBool("AttackDown", false);
            if(!AttackDownOnce){
                StartCoroutine(camera_shake_script.Shake(0.3f, 2));
                AttackDownOnce = true;
                do_climb_player.HeadCheckScript.gameObject.SetActive(true);
            }
            rigid.velocity = Vector2.zero;

            AdmitMovementPlayerFromAttackDownEndTimeNow += Time.deltaTime;
            if(AdmitMovementPlayerFromAttackDownEndTimeNow >= AttackDownEndWhileTime){
                //数秒間まったら復活。
                anim.SetBool("AttackDownEnd", true);
                AdmitMovementPlayerFromAttackDownEndTimeNow = 0;
                AttackDownObjectColOnTimeNow = 0;

                OnceAttackMagicAreaEffect = false;
                AttackDownNow = false;
                // ResetAttacks();

            }else{
                player_move_script.PermitMove = false;
                AttackDownEndAfterWaitTimeNow = 0;
                if(!OnceAttackMagicAreaEffect){
                    effect_manager.EffectCreateWithPrefab(EffectManager.EffectMode.Dush);
                    AttackDownAudioSource.PlayOneShot(AttackDownSoundsController.audios["AttackDownEnd"]);
                    AttackDownColliderObject.SetActive(true);
                    OnceAttackMagicAreaEffect = true;
                }
            }
            AttackDownStartOnce = false;
        }

        if(TimeFromAttack){
            TimeFromAttackLeftNow += Time.deltaTime;
            rigid.velocity = Vector2.zero;
            if(0.5f < TimeFromAttackLeftNow){
                TimeFromAttack = false;
                player_move_script.PermitXMove = true;
                rigid.gravityScale = DefaultGravityScale;
                TimeFromAttackLeftNow = 0;
            }
        }


        if (AttackEnd && !AttackDownNow){
            if (attack_action.WasPressedThisFrame())
            {
                if(player_status.SteminaCheck(stemina_value_set.stemina_value["NormalAttack"])){
                    AttackKeyWhileGoAndBigAttackStore();
                }
            }
            else if(attack_action.WasReleasedThisFrame())
            {
                if(player_status.SteminaCheck(stemina_value_set.stemina_value["NormalAttack"])){
                    AttackUpAndBIgAttackStore();
                }
            }
        }

        if (Input.GetKeyDown(SpecialAttackKey) && !player_status.SpecialAttackMode && player_status.SpecialAttackPermit)
        {
            AwakingGoPlayer();
        }
        if(player_status.Death){
            if(Time.timeScale == 0.5f){
                Time.timeScale = 1;
            }
        }
        if (!GardParryAnimationEnd)
        {
            GardAnimationEndTimeNow += Time.deltaTime;
            if(GardAnimationEndTimeNow > AnimatorPlus.GetAnimationClipLength(anim, animation_name_manager_player.ParryName))
            {
                Debug.Log("GardParryAnimationEnd");
                AttackPermit = true;
                GardObject.SetActive(false);
                GardParryAnimationEnd = true;
                player_move_script.enabled = true;
                ParryMomentPermit = false;
                GardAnimationEndTimeNow = 0;
            }
        }
        else
        {
            GardParryMode = true;

            GardAnimationEndTimeNow = 0;
        }
        //if (player_status.BlockMode)
        //{
        //    GardObject.SetActive(true);
        //    if (attack_action.WasPressedThisFrame() && !ParryOnce)
        //    {
        //        // パリィボタンを押したら
        //        if (GardParryAnimationEnd && ParryPermit && ParryMomentPermit)
        //        {
        //            anim.SetTrigger(animation_name_manager_player.ParryName);
        //            GardParryAnimationEnd = false;
        //            ParryMomentPermit = false;
        //            GardParryMode = true;
        //        }
        //    }
        //}
        //if (gard_action.WasPressedThisFrame())
        //{
        //    if (player_status.SteminaCheck(stemina_value_set.stemina_value["GardAttacked"])){
        //        if(BlockPermit){
        //            if(!BlockOnce){
        //                anim.SetTrigger(animation_name_manager_player.BlockName);
        //                BlockOnce = true;
        //            }
        //            GardOn();
        //        }
        //    }else{
        //        GardUp();
        //    }
        //}else if (gard_action.WasReleasedThisFrame())
        //{
        //    GardUp();
        //}

        player_status.GardParryAnimationMode = this.GardParryMode;

        if(AttackMovePermit){
            AttackPermitMoveNow += Time.deltaTime;
            if(AttackPermitMoveNow > 0.1f){
                player_move_script.PermitMove = true;
                AttackMovePermit = false;
                AttackPermitMoveNow = 0;
            }
        }else{
            AttackPermitMoveNow = 0;
        }

        //if(!player_status.BlockMode && GardObject != null){
        //    GardObject.SetActive(false);
        //    BlockOnce = false;
        //}
        //else if(player_status.BlockMode)
        //{
        //    GardObject.SetActive(true);
        //}

    }

    private void FixedUpdate() {
        if(player_status.BlockMode && !player_move_script.ground_check_script.Ground && !player_status.GardAttackedMode){
            rigid.velocity = new Vector2(rigid.velocity.x, -5);
        }

        if(do_climb_player.HoldWallNow){
            player_status.SteminaRangeSet(stemina_value_set.stemina_value["HoldClimb"]);
            if(!player_status.SteminaCheck(stemina_value_set.stemina_value["HoldClimb"])){
                //壁をつかんでてスタミナがなかったら。　手を放す
                do_climb_player.ClimbLeaveMode = true;
                
            }else{
            }
        }
        if(player_status.GardAttackedMode){
            GardAttackedModeToFalseTimeNow += Time.deltaTime;
            if(GardAttackedModeToFalseTimeNow > 1.5f){
                player_status.GardAttackedMode = false;
                GardAttackedModeToFalseTimeNow = 0;
            }
        }
    }
    public void GardParryStart(){
        Debug.Log("GardParryStart---");
    }
    public void GardParryPermitEndAnimation(){
        GardParryMode = false;
    }
    public void ResetAttacks()
    {
        Attack1 = false;
        Attack2 = false;
        Attack3 = false;
        AttackEnd = true;
        player_move_script.PermitMove = true;
        Attack1ColliderObject.SetActive(false);
        Attack2ColliderObject.SetActive(false);
        Attack3ColliderObject.SetActive(false);
        AttackDownColliderObject.SetActive(false);
        AttackUp2ColliderObject.SetActive(false);
        AttackUpColliderObject.SetActive(false);
        AttackNowCount = 0;
        AttackNowOnFlyCount = 0;
    }
    public void AttacksPlayStart()
    {
        AttackEnd = false;

    }
    public void PlayerStatusUp()
    {
        player_status.Attack = player_status.AttackUp;
    }
    public void PlayerStatusReset()
    {
        player_status.Attack = player_status.InitAttack;

    }



    public void AttacksMiddle()
    {
        if (attack_collider_get.AttackColliderMode)
        {
            //当たった場合
            SoundChangeAttack.AudioPlay(AttackMode.AttackHit);
            attack_collider_get.AttackColliderMode = false;

        }else if (!attack_collider_get.AttackColliderMode)
        {
            //空振りの場合
            SoundChangeAttack.AudioPlay(AttackMode.AttackNone);
        }


    }
    public void AttacksEnd()
    {
        AttackEnd = true;
        AttackMovePermit = true;

        // Attack1_collider_toggle.isOn = false;
        // Attack2_collider_toggle.isOn = false;
        // Attack3_collider_toggle.isOn = false;
        Attack1ColliderObject.SetActive(false);
        Attack2ColliderObject.SetActive(false);
        Attack3ColliderObject.SetActive(false);
        AttackUp2ColliderObject.SetActive(false);
        AttackUpColliderObject.SetActive(false);

        AttackNowCount += 1;
        if(AttackNowCount >= AttackNamesOrder.Count){
            AttackNowCount = 0;
        }

        AttackNowOnFlyCount += 1;
        if(AttackNowOnFlyCount >= AttackNamesOrderOnFly.Count){
            AttackNowOnFlyCount = 0;
        }
        //Attack1ColliderObject.transform.parent.gameObject.SetActive(false);
    }


    public void Attack1PlayStart()
    {
        Attack1 = true;
        Attack3End = false;
        // Attack1_collider_toggle.isOn = true;
        Attack1ColliderObject.SetActive(true);
    }
    public void Attack2PlayStart()
    {


        Attack2 = true;
        // Attack2_collider_toggle.isOn = true;
        Attack2ColliderObject.SetActive(true);

    }
    public void Attack3PlayStart()
    {
        // Attack3_collider_toggle.isOn = true;
        Attack3 = true;
        Attack3ColliderObject.SetActive(true);
    }
    public void AttackUpPlayStart()
    {
        // .SetActive(true);
        AttackUpColliderObject.SetActive(true);
    }

    public void AttackUp2PlayStart()
    {
        AttackUp2ColliderObject.SetActive(true);
    }
    public void AttackDownEnd(){
        AttackDownColliderObject.SetActive(false);
    }

    //こうげきなどスマホに合わせるため関数としてまとめておく

    public void AwakingGoPlayer()
    {
        //覚醒モード
        this.gameObject.GetComponent<SpriteRenderer>().material.SetColor("_Color", SpecialAttackMyColor);
        PlayerStatusUp();
        game_controller_script.ImageSpecialInto.GetComponent<FillColorChange>().ColorChangeReset();
        player_status.SpecialAttackMode = true;
        player_status.SpecialAttackPermit = false;
    }

    public void GardOn()
    {
        if(BlockPermit){
            player_status.BlockMode = true;
            AttackPermit = false;
            // player_move_script.JumpNow = false;
            if(!GardOnOnce){
                // rigid.velocity = Vector2.zero;
                ResetAttacks();
                GardOnOnce = true;
            }
            anim.SetBool(animation_name_manager_player.IdleBlockName, true);
            StoreReset();
 
        }
    }

    public void GardUp()
    {
        player_status.BlockMode = false;
        // BlockOnce = false;
        // player_move_script.JumpNow = false;
        Debug.Log("GardUP-----------------------------------------------");
        player_status.BlockDefenseHere = false;
        AttackPermit = true;
        player_status.NextAttackedNone = false;
        player_move_script.JumpOnce = false;
        anim.SetBool(animation_name_manager_player.IdleBlockName, false);
        StoreReset();
        GardOnOnce = false;
        ResetAttacks();
        // BlockPermit = false;
        // MakeT<bool> PermitGard = new MakeT<bool>();
        // PermitGard.ChangeValueByTime(true, PermitGardTime, (value) => {
        //     BlockPermit = value;
        // });
        once = false;
    }

    public void StoreReset()
    {
        time_now_big_attack = 0;
        time_store_now_go = 0;
        time_attack_now = 0;
        once_audio_play_bigAttack = false;
        //rigid.velocity = Vector2.zero;
    }



    public bool ReturnAttackActiveSelfProblem(){
        if(Attack1ColliderObject.activeSelf || Attack2ColliderObject.activeSelf || Attack3ColliderObject.activeSelf){
            return true;
        }
        return false;
    }
    private IEnumerator OnBlockStartCoroutine(){
        yield return new WaitForSeconds(AnimatorPlus.GetAnimationClipLength(anim, "Block"));
        BlockStart_Mode = false;
        
    }

    public void AttackKeyWhileGoAndBigAttackStore()
    {
        if(!AttackPermit){
            return;
        }
        // if(!player_move_script.JumpNow){
        //     rigid.gravityScale = GravityScaleAttackStore;
        // }else{
        //     rigid.gravityScale = DefaultGravityScale;
        // }

        //time_now_big_attackは話したときに何秒貯めていたか
        //time_now_big_attack += Time.deltaTime;
        if(!once_attack){
            // player_move_script.PermitMove = false;
            once_attack = true;
        }
        player_move_script.enabled = false;
        anim.SetBool(animation_name_manager_player.MoveAnimationKeyName, false);
        if(ground_check_script.Ground){
            rigid.velocity = new Vector2(0, rigid.velocity.y);
            if(time_now_big_attack > 0.1f)
            {
                effect_manager.EffectShow(EffectManager.EffectMode.Store);
                //貯めてるときは動かない。
                anim.SetBool(animation_name_manager_player.StoreName, true);

            }
        }else{
            rigid.velocity = new Vector2(0, 0);
        }

    }
    public void AttackUpAndBIgAttackStore()
    {
        once_attack = false;
        tweener.Kill();
        rigid.gravityScale = 0;
        player_move_script.PermitXMove = false;
        Debug.Log("rigid.gravityScale----------------------");
        effect_manager.EffectHide(EffectManager.EffectMode.Store);
        player_move_script.enabled = true;
        anim.SetBool(animation_name_manager_player.StoreName, false);

        chase_camera_to_player.PermitMove = true;
        TimeFromAttack = true;
        if(ground_check_script.Ground){
            if (time_now_big_attack > StoreSpecialBigAttackTimePermit)
            {
                //ある程度貯めて解放した後
                anim.SetTrigger(animation_name_manager_player.BigAnimationName);
                big_attack_or_store_audio.PlayAudio(BigAttackOrStore.BigAttack, StoreCharge.None);
                player_status.SteminaRangeSet(stemina_value_set.stemina_value["StoreAttack"]);
                
                ResetAttacks();
            }
            else
            {
                big_attack_or_store_audio.AudioReset();
                if(AttackEnd && AttackPermit){
                    //普通の攻撃をするだけ。
                    Debug.Log("AttackName: " + AttackNamesOrder[AttackNowCount]);
                    anim.SetTrigger(AttackNamesOrder[AttackNowCount]);
                    player_status.SteminaRangeSet(stemina_value_set.stemina_value["NormalAttack"]);
                }
            }
            if(time_now_big_attack > 1){
                GameObject StoreAttack = Instantiate(StoreAttackCreatePrefab, StoreAttackCreatePosition.transform.position, Quaternion.identity);
                WindPowerScript wind_power = StoreAttack.GetComponent<WindPowerScript>();
                wind_power.SpeedAndVectorAttackSet(2, this.transform.localScale.x, player_status.Attack / 2);

            }
        }else if(!ground_check_script.Ground){
            //空中にいたら
            if(AttackEnd && AttackPermit){
                //普通の攻撃をするだけ。
                anim.SetTrigger(AttackNamesOrderOnFly[AttackNowOnFlyCount]);
                player_status.SteminaRangeSet(stemina_value_set.stemina_value["NormalAttack"]);
            }
        }
        StoreReset();
    }
    public void AttackedEvent(){
        GardUp();
        Debug.Log("AttackedEvent__?????");
        GardObject.SetActive(false);
    }

    public void AttackShakingCamera(float magnitude){
        if(magnitude == 0){
            StartCoroutine(camera_shake_script.Shake(0.1f, ShakingCameraPowerByAttacking));
        }else{
            StartCoroutine(camera_shake_script.Shake(0.1f, magnitude));
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "WindPower")
        {
            OnWindPower = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "WindPower")
        {
            OnWindPower = false;
        }
    }
}
