using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;
public class PlayerSwordManControllerScript : SerializedMonoBehaviour
{
    [SerializeField]
    public List<string> AttackNamesOrder = new List<string>();

    public bool Attack1 = false;
    public bool Attack2 = false;
    public bool Attack3 = false;
    public bool Attack3End = false;

    int AttackNowCount;

    public bool AttackEnd = true;
    Animator anim;
    public float AttackStartCanTime;
    GameObject AttackSoundObject;
    GameObject GardSoundObject;
    public GameObject GardObject;
    public GameObject PlayerTeleporrtingObject;
    GameObject GameController;

    GameControllerScript game_controller_script;
    BigAttackOrStoreChangeAudioPlay big_attack_or_store_audio;
    public AudioPlayScript big_attack_or_store_audio_play_script;

    public bool AttackColliderMode = false;
    public bool AttackSoundMode = false;

    public KeyCode AttackKey;
    public KeyCode GardKey;
    public KeyCode SpecialAttackKey;

    public KeyCode GardParryKey;
    private SoundChnageAttack SoundChangeAttack;

    public bool collisionAttack;

    [Header("攻撃コライダー一覧")]
    public GameObject Attack1ColliderObject;
    public GameObject Attack2ColliderObject;
    public GameObject Attack3ColliderObject;

    private Toggle Attack1_collider_toggle;
    private Toggle Attack2_collider_toggle;
    private Toggle Attack3_collider_toggle;

    [HideInInspector]
    public Toggle GardObject_toggle;

    private BoxCollider2D Attack1Collider;
    private BoxCollider2D Attack2Collider;
    private BoxCollider2D Attack3Collider;

    public GameObject enemy;

    public AudioSource TeleportSound;

    PlayerStatus player_status;

    public bool BlockPermit = true;
    public bool BlockKey = false;
    public bool BlockClider = false;

    public bool Hurt;
    public bool Dead;
    public bool AttackPermit = true;
    public bool PermitAll = true;
    public bool StoreNow = false;
    public bool StorePermit = true;
    bool once = false;

    bool once_audio_play_bigAttack;

    public Color32 Myinitcolor;
    public Color32 SpecialAttackMyColor;

    PlayerMoveScript player_move_script;
    
    [Header("時間を測るよう")]
    public float time = 0;
    public float time_2 = 0;
    public float time_now_big_attack = 0;
    public float time_now_big_attack_next = 0;
    float time_attack_now = 0;

    [Header("時間を指定")]
    public float StoreSpecialBigAttackTimePermit;

    public float big_attack_next_permit_time = 0;



    public float BigAttackPrefabForwardsSpeed;

    public GameObject BigAttackPrefab;

    public GameObject WindPowerMakingPlaceObject;

    float time_store_now_go;

    Rigidbody2D rigid;

    GroundCheckScript ground_check_script;

    AttackColliderGetScript attack_collider_get;

    GardParryControllerScript gard_parry_controller;

    AnimatorSpeedChange animator_spped_change_script;

    CameraShakeScript camera_shake_script;

    AnimationNameManagerPlayerPro animation_name_manager_player;

    public float PermitGardTime;

    float TeleportTimeNow;
    public float TeleportTime;

    bool once_awaking;

    bool AwakingNow;

    bool BlockOnce = false;

    public bool BlockStart_Mode;


    
    public bool GardParryMode = false;

    bool GardParryAnimationEnd = true;


    bool ParryOnce = false;

    public GameObject Ground;

    bool attack_end_once = false;

    float AttackPermitMoveNow;
    Vector3 PositionMine;

    bool AttackMovePermit;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        
        player_status = this.gameObject.GetComponent<PlayerStatus>();

        Attack1ColliderObject = player_status.AttackColiders[0];
        Attack2ColliderObject = player_status.AttackColiders[1];
        Attack3ColliderObject = player_status.AttackColiders[2];

        Attack1_collider_toggle = Attack1ColliderObject.GetComponent<Toggle>();
        Attack2_collider_toggle = Attack2ColliderObject.GetComponent<Toggle>();
        Attack3_collider_toggle = Attack3ColliderObject.GetComponent<Toggle>();
        
        animation_name_manager_player = this.gameObject.GetComponent<AnimationNameManagerPlayerPro>();

        Debug.Log("PlayerTags: " + GameObject.FindGameObjectsWithTag("Player").Length);

        gard_parry_controller = this.gameObject.GetComponent<GardParryControllerScript>();
        if(GardObject != null){
            GardObject_toggle = GardObject.GetComponent<Toggle>();
            GardObject_toggle.isOn = false;
        }

        GameController = GameObject.FindWithTag("GameController");
        game_controller_script = GameController.GetComponent<GameControllerScript>();
        AttackSoundObject = game_controller_script.AttackSoundObject;
        GardSoundObject = game_controller_script.GardSoundObject;
        SoundChangeAttack = AttackSoundObject.GetComponent<SoundChnageAttack>();
        Myinitcolor = this.gameObject.GetComponent<SpriteRenderer>().color;
        player_move_script = this.gameObject.GetComponent<PlayerMoveScript>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        attack_collider_get = this.gameObject.GetComponent<AttackColliderGetScript>();
        big_attack_or_store_audio = game_controller_script.BigAttackOrStoreChangeAudioObject.GetComponent<BigAttackOrStoreChangeAudioPlay>();
        big_attack_or_store_audio_play_script = big_attack_or_store_audio.GetComponent<AudioPlayScript>();
        if(Camera.main != null){
            camera_shake_script = Camera.main.GetComponent<CameraShakeScript>();
        }

        animator_spped_change_script = this.gameObject.GetComponent<AnimatorSpeedChange>();
        ground_check_script = Ground.GetComponent<GroundCheckScript>();
        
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
        if(!AttackEnd){

            player_move_script.PermitMove = false;
            rigid.velocity = Vector2.zero;
        }else{
            
        }
        if (player_status.Death)
        {
            AttackPermit = false;
            ResetAttacks();
            StoreNow = false;
            anim.SetBool(animation_name_manager_player.StoreName, StoreNow);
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
            StoreNow = false;
            anim.SetBool(animation_name_manager_player.StoreName, StoreNow);
            
            if(animation_name_manager_player.move_animation_mode == AnimationNameManagerPlayerPro.MoveAnimationMode.Int){
                anim.SetInteger(animation_name_manager_player.MoveAnimationKeyName, 0);
            }else{
                anim.SetBool(animation_name_manager_player.MoveAnimationKeyName, false);
            }


            return;
        }


        if(!player_status.BlockMode){
           if (Input.GetKey(AttackKey) && Input.GetKey(GardKey))
            {
                return;
            }
        }
 
        time_now_big_attack_next += Time.deltaTime;
        if(ground_check_script != null){
            if (!ground_check_script.Ground)
            {
                StoreReset();
            }
        }
         
        if (Input.GetKey(AttackKey))
        {
            AttackGoAndBigAttackStore();
        }
        else if(Input.GetKeyUp(AttackKey))
        {
            AttackUpAndBIgAttackStore();
        }
        if (Input.GetKeyDown(SpecialAttackKey) && !player_status.SpecialAttackMode && player_status.SpecialAttackPermit && !StoreNow)
        {
            AwakingGoPlayer();
        }
        anim.SetBool(animation_name_manager_player.StoreName, StoreNow);


        if (Input.GetKey(GardKey) && !StoreNow)
        {
            if(!player_status.Attacked_mode){
                if(BlockPermit){
                    if(!BlockOnce){
                        anim.SetTrigger(animation_name_manager_player.BlockName);
                        rigid.velocity = new Vector2(0, 0);
                        BlockOnce = true;
                    }
                    // rigid.velocity = new Vector2(0, rigid.velocity.y);

                    GardOn();
                }
            }

        }else if (Input.GetKeyUp(GardKey) && !StoreNow)
        {
            GardUp();
        }
 
            
        if(player_status.BlockMode){
            if(Input.GetKeyDown(GardParryKey) && !ParryOnce){
                if(GardParryAnimationEnd){
                    anim.SetTrigger("GardParry");
                    GardParryAnimationEnd = false;

                    // GardParryMode = true;
                }
                // ParryOnce = true;
            }
        }
        
        player_status.GardParryAnimationMode = this.GardParryMode;
        // if(GardParryAnimationEnd){
        //     if(!anim.GetCurrentAnimatorStateInfo(0).IsName(animation_name_manager_player.BlockName)){
        //         if(!anim.GetCurrentAnimatorStateInfo(0).IsName(animation_name_manager_player.IdleBlockName) && BlockMode){
        //             Debug.Log("Gard------------------FALSE===============");
        //             BlockMode = false;
        //         }
        //     }
        // }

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

        if(!player_status.BlockMode && GardObject_toggle != null){
            Debug.Log("すぐにBlockOnce Falseになってるーーーーーーーーーーーーー");
            GardObject_toggle.isOn = false;
            BlockOnce = false;
        }
        //anim.*("Block", BlockMode);

    }

    private void FixedUpdate() {
        if (!player_status.SpecialAttackMode && !player_status.SpecialAttackPermit && player_status.ImageSpecialInto.fillAmount != 1)
        {
            animator_spped_change_script.speed = 1;
            once_awaking = false;
            AwakingNow = false;

            //覚醒モードじゃないとき、増やしていく マックスになったら実行できる
            time += Time.deltaTime;
            if (time > player_status.SpecialAttackIncreaseTime)
            {
                // player_status.SliderAttackSpecialSet(player_status.SpecialAttackIncreaseTimeForIncreaseGeji);
                time = 0;
            }
        }



        if (player_status.SpecialAttackMode && !player_status.SpecialAttackPermit)
        {
            //覚醒モードの時に発生させる。

            AwakingNow = true;
            time_2 += Time.deltaTime;
            TeleportTimeNow += Time.deltaTime;
            if(!once_awaking){
                animator_spped_change_script.speed = 2;
                TeleportSound.Play();
                once_awaking = true;

            }
            if(time_2 > player_status.SpecialAttackDecreaseTime)
            {
                if(TeleportTimeNow > TeleportTime){
                    GameObject PlayerTeleportOb = Instantiate(PlayerTeleporrtingObject, this.transform.position, Quaternion.identity);
                    PlayerSwordManTeleportingObject teleportingObject = PlayerTeleportOb.GetComponent<PlayerSwordManTeleportingObject>();
                    
                    // Sprite sprite_teleporting = this.gameObject.GetComponent<SpriteRenderer>().sprite;
                    // teleportingObject.GetComponent<SpriteRenderer>().sprite = sprite_teleporting;
                    teleportingObject.Direction = this.transform.localScale.x;
                    
                    // teleportingObject.info = anim.GetCurrentAnimatorStateInfo(0);
                    // teleportingObject.AnimationTimeNow = anim.GetCurrentAnimatorStateInfo(0).normalizedTime;
                    TeleportTimeNow = 0;
                }
                // player_status.SliderAttackDownSpecialSet(player_status.SpecialAttackDecreaseTimeForDecreaseGeji);
                time_2 = 0;
            }
        }else{
            TeleportSound.Stop();
        }
    }
    public void GardParryStart(){
        StartCoroutine(GardParryCoroutine());

    }

    private IEnumerator GardParryCoroutine(){
        yield return new WaitForSeconds(AnimatorPlus.GetAnimationClipLength(anim, "Parry"));
        GardParryAnimationEnd = true;
    }
    public void ResetAttacks()
    {
        Attack1 = false;
        Attack2 = false;
        Attack3 = false;
        AttackEnd = true;
        player_move_script.PermitMove = true;
        Attack1_collider_toggle.isOn = false;
        Attack2_collider_toggle.isOn = false;
        Attack3_collider_toggle.isOn = false;
        AttackNowCount = 0;
    }
    public void AttacksPlayStart()
    {
        AttackEnd = false;
        //Attack1ColliderObject.transform.parent.gameObject.SetActive(true);

    }
    public void PlayerStatusUp()
    {
        player_move_script.speed = player_move_script.speed + player_move_script.SpeedIncrease;
        player_move_script.speedRunUp_SpecialMode = player_move_script.speed + 3;
        player_status.Attack = player_status.AttackUp;
        player_move_script.speedSpecialInit = player_move_script.speed;
    }
    public void PlayerStatusReset()
    {
        player_move_script.speed = player_move_script.speedInit;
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
        Debug.Log("AttacksEndきてるんだけどおおおおおおおおおおおお ProtType");
        AttackEnd = true;
        AttackMovePermit = true;

        Attack1_collider_toggle.isOn = false;
        Attack2_collider_toggle.isOn = false;
        Attack3_collider_toggle.isOn = false;

        AttackNowCount += 1;
        if(AttackNowCount >= AttackNamesOrder.Count){
            AttackNowCount = 0;
        }
        //Attack1ColliderObject.transform.parent.gameObject.SetActive(false);
    }



    public void Attack1PlayStart()
    {
        Attack1 = true;
        Attack3End = false;
        Attack1_collider_toggle.isOn = true;
        // StartCoroutine()
    }
    public void Attack2PlayStart()
    {


        Attack2 = true;
        Attack2_collider_toggle.isOn = true;

    }
    public void Attack3PlayStart()
    {
        Attack3_collider_toggle.isOn = true;
        Attack3 = false;
        Attack1 = false;
        Attack2 = false;
        Attack3End = true;
    }
    public void StorePlayAudio(float time_now)
    {
        float half_time_now = StoreSpecialBigAttackTimePermit / 2;
        //big_attack_or_store_audio = game_controller_script.BigAttackOrStoreChangeAudioObject.GetComponent<BigAttackOrStoreChangeAudioPlay>();
        if (time_now >= 0 && time_now <= StoreSpecialBigAttackTimePermit)
        {
            if (!once_audio_play_bigAttack)
            {
                big_attack_or_store_audio.PlayAudio(BigAttackOrStore.Store, StoreCharge.half_until);
                once_audio_play_bigAttack = true;
            }

        }
        else if (time_now > StoreSpecialBigAttackTimePermit)
        {
            if (once_audio_play_bigAttack)
            {
                big_attack_or_store_audio.PlayAudio(BigAttackOrStore.Store, StoreCharge.last_until);
                once_audio_play_bigAttack = false;
            }
        }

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
            player_move_script.JumpNow = false;
            ResetAttacks();
            anim.SetBool(animation_name_manager_player.IdleBlockName, true);
            GardObject_toggle.isOn = true;
            StoreReset();
 
        }
    }

    public void GardUp()
    {
        player_status.BlockMode = false;
        // BlockOnce = false;
        player_move_script.JumpNow = false;
        GardObject_toggle.isOn = false;
        player_status.BlockDefenseHere = false;
        AttackPermit = true;
        player_status.NextAttackedNone = false;
        anim.SetBool(animation_name_manager_player.IdleBlockName, false);
        StoreReset();
        // BlockPermit = false;
        // MakeT<bool> PermitGard = new MakeT<bool>();
        // PermitGard.ChangeValueByTime(true, PermitGardTime, (value) => {
        //     BlockPermit = value;
        // });
        once = false;
    }

    public void StoreReset()
    {
        StoreNow = false;
        time_now_big_attack = 0;
        time_store_now_go = 0;
        time_now_big_attack_next = 0;
        time_attack_now = 0;
        once_audio_play_bigAttack = false;
        //rigid.velocity = Vector2.zero;
    }



    public void AttackGoAndBigAttackStore()
    {
        if(!AttackPermit){
            return;
        }
        time_now_big_attack += Time.deltaTime;
        time_store_now_go += Time.deltaTime;
        time_attack_now += Time.deltaTime;
        // player_move_script.RollReset();

        if(time_attack_now > 0.1f)
        {
            rigid.velocity = new Vector2(0, rigid.velocity.y);
        }
        if (time_now_big_attack_next > big_attack_next_permit_time)
        {
            if (time_store_now_go > 0.2f && StorePermit)
            {
                player_move_script.PermitMove = false;
                StorePlayAudio(time_now_big_attack);
                StoreNow = true;
            }
            else
            {
                if (!StorePermit)
                {
                    big_attack_or_store_audio_play_script.AudioReset();
                }
                StoreNow = false;
            }
            time_now_big_attack_next = 0;
        }else{
            if(player_move_script.RollMode){
                player_move_script.RollReset();
            }
        }
        if (ground_check_script.Ground)
        {
            player_move_script.JumpNow = false;
        }
    }
    // public void OnBlockStart(){
    //     StartCoroutine(OnBlockStartCoroutine());
    // }
    private IEnumerator OnBlockStartCoroutine(){
        Debug.Log("--------------BLOCKSTARTMODECHANGE----------------");
        yield return new WaitForSeconds(AnimatorPlus.GetAnimationClipLength(anim, "Block"));
        BlockStart_Mode = false;
        
    }

    public void AttackUpAndBIgAttackStore()
    {
        StoreNow = false;
        player_move_script.PermitMove = true;
        if (time_now_big_attack > StoreSpecialBigAttackTimePermit)
        {

            GameObject BigAttackClone = Instantiate(BigAttackPrefab, WindPowerMakingPlaceObject.transform.position, Quaternion.identity);
            Debug.Log(BigAttackClone + "----------------------------");
            Debug.Log(BigAttackClone.GetComponent<WindPowerScript>() + "-----------------------WINDPOWER----------------");
            Debug.Log("PlayerStatus Check: " + player_status);
            BigAttackClone.GetComponent<WindPowerScript>().SpeedAndVectorAttackSet(BigAttackPrefabForwardsSpeed, this.transform.localScale.x, player_status.BigAttackPower);
            anim.SetTrigger(animation_name_manager_player.BigAnimationName);
            big_attack_or_store_audio.PlayAudio(BigAttackOrStore.BigAttack, StoreCharge.None);

        }
        else
        {
            big_attack_or_store_audio.AudioReset();
            Debug.Log("AttackNowCount-----------------------: " + AttackNowCount);
            if(AttackEnd && AttackPermit){
                anim.SetTrigger(AttackNamesOrder[AttackNowCount]);
            }
        }
        StoreReset();
    }

    public void AttackedEvent(){
        GardUp();
        GardObject_toggle.isOn = false;
        time_now_big_attack = 0;
    }

}
