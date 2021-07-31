using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class PlayerSwordManControllerScript : MonoBehaviour
{
    public bool Attack1 = false;
    public bool Attack2 = false;
    public bool Attack3 = false;
    public bool Attack3End = false;


    public bool AttackEnd = true;
    Animator anim;
    public float AttackStartCanTime;
    GameObject AttackSoundObject;
    GameObject GardSoundObject;
    public GameObject GardObject;
    GameObject GameController;

    GameControllerScript game_controller_script;
    BigAttackOrStoreChangeAudioPlay big_attack_or_store_audio;
    public AudioPlayScript big_attack_or_store_audio_play_script;

    public bool AttackColliderMode = false;
    public bool AttackSoundMode = false;

    public KeyCode AttackKey;
    public KeyCode GardKey;
    public KeyCode SpecialAttackKey;
    private SoundChnageAttack SoundChangeAttack;
    float NowTime = 0;

    public bool collisionAttack;

    [Header("攻撃コライダー一覧")]
    public GameObject Attack1ColliderObject;
    public GameObject Attack2ColliderObject;
    public GameObject Attack3ColliderObject;

    private Toggle Attack1_collider_toggle;
    private Toggle Attack2_collider_toggle;
    private Toggle Attack3_collider_toggle;
    private Toggle GardObject_toggle;

    private BoxCollider2D Attack1Collider;
    private BoxCollider2D Attack2Collider;
    private BoxCollider2D Attack3Collider;

    public GameObject enemy;

    PlayerStatus player_status;

    public bool BlockMode = false;
    public bool BlockPermit = true;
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
    //Smartphone

    public bool TouchAttack;
    public bool TouchEscape;
    public bool TouchGard;
    public bool TouchAwakeing;
    public bool TouchDown;

    public bool TouchNow;
    GroundCheckScript ground_check_script;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        Attack1_collider_toggle = Attack1ColliderObject.GetComponent<Toggle>();
        Attack2_collider_toggle = Attack2ColliderObject.GetComponent<Toggle>();
        Attack3_collider_toggle = Attack3ColliderObject.GetComponent<Toggle>();
        player_status = this.gameObject.GetComponent<PlayerStatus>();
        GardObject_toggle = GardObject.GetComponent<Toggle>();
        GardObject_toggle.isOn = false;
        GameController = GameObject.FindWithTag("GameController");
        game_controller_script = GameController.GetComponent<GameControllerScript>();
        AttackSoundObject = game_controller_script.AttackSoundObject;
        GardSoundObject = game_controller_script.GardSoundObject;
        SoundChangeAttack = AttackSoundObject.GetComponent<SoundChnageAttack>();
        Myinitcolor = this.gameObject.GetComponent<SpriteRenderer>().color;
        player_move_script = this.gameObject.GetComponent<PlayerMoveScript>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();

        big_attack_or_store_audio = game_controller_script.BigAttackOrStoreChangeAudioObject.GetComponent<BigAttackOrStoreChangeAudioPlay>();
        big_attack_or_store_audio_play_script = big_attack_or_store_audio.GetComponent<AudioPlayScript>();

        ground_check_script = this.gameObject.transform.Find("GroundCheck").GetComponent<GroundCheckScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!player_status.SpecialAttackMode && !player_status.SpecialAttackPermit && player_status.SliderSpecialAttackObject.GetComponent<Slider>().value != 1)
        {
            //覚醒モードじゃないとき、増やしていく マックスになったら実行できる
            time += Time.deltaTime;
            if (time > player_status.SpecialAttackIncreaseTime)
            {
                player_status.SliderAttackSpecialSet(player_status.SpecialAttackIncreaseTimeForIncreaseGeji);
                time = 0;
            }
        }

        if (player_status.SpecialAttackMode && !player_status.SpecialAttackPermit)
        {
            //覚醒モードの時に発生させる。
            time_2 += Time.deltaTime;
            if(time_2 > player_status.SpecialAttackDecreaseTime)
            {
                player_status.SliderAttackDownSpecialSet(player_status.SpecialAttackDecreaseTimeForDecreaseGeji);
                time_2 = 0;
            }
        }
        if (player_move_script.RollMode)
        {
            TouchReset();
            return;
        }

        if (Dead)
        {
            AttackPermit = false;
            ResetAttacks();
            StoreNow = false;
            anim.SetBool("Store", StoreNow);
            anim.SetInteger("AnimState", 0);
            anim.SetBool("Jump", false);
            return;
        }
        if (!PermitAll)
        {
            StoreNow = false;
            anim.SetBool("Store", StoreNow);
            anim.SetInteger("AnimState", 0);
            return;
        }
        if (TouchAttack && TouchGard)
        {
            TouchReset();
            StoreReset();
            return;
        }
        time_now_big_attack_next += Time.deltaTime;

        if (TouchAwakeing && !player_status.SpecialAttackMode && player_status.SpecialAttackPermit) {
            TouchReset();
            AwakingGoPlayer();
        }

        anim.SetBool("Store", StoreNow);
    }

    public void BlockReset()
    {
        BlockMode = false;
        GardObject_toggle.isOn = false;
        anim.SetBool("IdleBlock", false);
    }
    public void ResetAttacks()
    {
        Attack1 = false;
        Attack2 = false;
        Attack3 = false;
        AttackEnd = true;
        Attack1_collider_toggle.isOn = false;
        Attack2_collider_toggle.isOn = false;
        Attack3_collider_toggle.isOn = false;
    }
    public void TouchReset()
    {
        TouchAttack = false;
        TouchEscape = false;
        TouchGard = false;
        TouchAwakeing = false;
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
        if (AttackColliderMode)
        {
            //当たった場合
            SoundChangeAttack.AudioPlay(AttackMode.AttackHit);
            AttackColliderMode = false;
        }else if (!AttackColliderMode)
        {
            //空振りの場合
            SoundChangeAttack.AudioPlay(AttackMode.AttackNone);
        }

    }
    public void AttacksEnd()
    {
        AttackEnd = true;
        Attack1_collider_toggle.isOn = false;
        Attack2_collider_toggle.isOn = false;
        Attack3_collider_toggle.isOn = false;
        if(enemy != null)
        {

            enemy = null;
        }

        //Attack1ColliderObject.transform.parent.gameObject.SetActive(false);
    }

    public void Attack1PlayStart()
    {
        Attack1 = true;
        Attack3End = false;
        Attack1_collider_toggle.isOn = true;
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
        NowTime = 0;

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
        game_controller_script.SliderSpecialAttackObject.GetComponent<FillColorChange>().ColorChangeReset();
        player_status.SpecialAttackMode = true;
        player_status.SpecialAttackPermit = false;
    }

    public void GardOn()
    {
        if (BlockPermit)
        {
            BlockMode = true;
            ResetAttacks();
            anim.SetTrigger("Block");
            anim.SetBool("IdleBlock", true);
            GardObject_toggle.isOn = true;
            player_move_script.JumpNow = false;
        }
        if (!once)
        {
            rigid.velocity = Vector2.zero;
            once = true;
        }
        StoreReset();
    }

    public void GardUp()
    {

        BlockMode = false;
        player_move_script.JumpNow = false;
        GardObject_toggle.isOn = false;
        player_status.BlockDefenseHere = false;
        anim.SetBool("IdleBlock", false);
        StoreReset();
        once = false;
    }

    public void StoreReset()
    {
        Debug.Log("StoreReset!!!!!!!!!!!!!!!!!!!!!!");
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
        time_now_big_attack += Time.deltaTime;
        time_store_now_go += Time.deltaTime;
        //Debug.Log(time_store_now_go);
        //Debug.Log(time_now_big_attack);
        if(GameController == null)
        {
            GameController = GameObject.FindWithTag("GameController");
        }
        game_controller_script = GameController.GetComponent<GameControllerScript>();
        player_move_script = this.gameObject.GetComponent<PlayerMoveScript>();

        big_attack_or_store_audio = game_controller_script.BigAttackOrStoreChangeAudioObject.GetComponent<BigAttackOrStoreChangeAudioPlay>();
        big_attack_or_store_audio_play_script = big_attack_or_store_audio.GetComponent<AudioPlayScript>();
        Debug.Log("ためてるなうーーーーー");
        time_attack_now += Time.deltaTime;
        // player_move_script.RollMode = false;
        // player_move_script.JumpNow = false;

        this.gameObject.layer = LayerMask.NameToLayer("Player");
        if(time_attack_now > 0.1f)
        {
            rigid.velocity = new Vector2(0, 0);
        }
        player_move_script.PermitMove = false;
        if (time_now_big_attack_next > big_attack_next_permit_time)
        {
            if (time_store_now_go > 0.2f && StorePermit)
            {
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

    public void AttackUpAndBIgAttackStore()
    {
        StoreNow = false;
        player_move_script.PermitMove = true;
        if(GameController == null)
        {
            GameController = GameObject.FindWithTag("GameController");
        }
        game_controller_script = GameController.GetComponent<GameControllerScript>();
        player_move_script = this.gameObject.GetComponent<PlayerMoveScript>();

        big_attack_or_store_audio = game_controller_script.BigAttackOrStoreChangeAudioObject.GetComponent<BigAttackOrStoreChangeAudioPlay>();
        big_attack_or_store_audio_play_script = big_attack_or_store_audio.GetComponent<AudioPlayScript>();
        if (time_now_big_attack > StoreSpecialBigAttackTimePermit)
        {

            Debug.Log("たまったぞって話したあああああああー！");
            GameObject BigAttackClone = Instantiate(BigAttackPrefab, WindPowerMakingPlaceObject.transform.position, Quaternion.identity);
            BigAttackClone.GetComponent<WindPowerScript>().SpeedAndVectorAttackSet(BigAttackPrefabForwardsSpeed, this.transform.localScale.x, player_status.BigAttackPower);
            anim.SetTrigger("BigAttack");
            big_attack_or_store_audio.PlayAudio(BigAttackOrStore.BigAttack, StoreCharge.None);

        }
        else
        {
            big_attack_or_store_audio.AudioReset();
            Debug.Log("すぐ話しちゃったじゃん");
            if (Attack1 == false && Attack2 == false && Attack3 == false && AttackEnd == true && !BlockMode)
            {
                //anim.SetBool("Attack1", true);
                anim.SetTrigger("Attack1");
            }
            else if (Attack2 == false && Attack1 == true && Attack3 == false && AttackEnd == true && !BlockMode)
            {
                //anim.SetBool("Attack2", true);
                anim.SetTrigger("Attack2");


            }
            else if (Attack3 == false && Attack1 == true && Attack2 == true && AttackEnd == true && !BlockMode)
            {
                //anim.SetBool("Attack3", true);
                anim.SetTrigger("Attack3");
            }
        }
        StoreReset();
    }
    private void OnCollisionStay2D(Collision2D collision)
    {

    }
    
    private void FixedUpdate()
    {
        
    }
}
