using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveScript : MonoBehaviour
{
    // public AudioSource JumpSound;
    public float x = 0;
    public float y = 0;
    float lastX = 0;
    float Xpower;
    float Ypower;
    public float speed;
    public float speedInit;
    public float speedSpecialInit;
    public float speedRunUp;
    public float speedRunUp_SpecialMode;
    public float JumpFlap;
    public bool JumpNow;

    public float RollSpeed;
    public float RollUpSpeed;
    public bool RollMode;

    public bool Hitting;

    public float SpeedIncrease;

    public GameObject GroundCheck;

    public GameObject JumpEffectPositionObject;

    public GameObject JumpEffect;
    
    public PhysicsMaterial2D physics_material_2d;
    Rigidbody2D rigid;
    GroundCheckScript ground_check_script;
    Animator anim;
    GameControllerScript game_controller_script;
    PlayerSwordManControllerScript player_controller_script;
    PlayerStatus player_status;


    bool once = false;

    bool SpeedUpMode = false;

    int VectorX;

    public KeyCode JumpKey;

    VectorFloatScript vector_float;

    public bool PermitMove = true;

    public bool PermitStartMove = true;

    public bool RollPermit = true;

    Vector2 MyLocalScale;

    bool JumpTwice;

    public bool JumpOnce;

    bool JumpOnceEffect;

    float JumpOnceTimeNow;

    float time;

    AnimationNameManagerPlayerPro animation_name_manager_player_pro;

    // Start is called before the first frame update
    void Start()
    {
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        anim = this.gameObject.GetComponent<Animator>();
        ground_check_script = GroundCheck.GetComponent<GroundCheckScript>();
        game_controller_script = GameObject.FindWithTag("GameController").GetComponent<GameControllerScript>();
        animation_name_manager_player_pro = this.gameObject.GetComponent<AnimationNameManagerPlayerPro>();

        speedInit = speed;
        player_controller_script = this.gameObject.GetComponent<PlayerSwordManControllerScript>();
        player_status = this.gameObject.GetComponent<PlayerStatus>();
        MyLocalScale = this.transform.localScale;
    }
    private void Update()
    {
        x = Input.GetAxisRaw("Horizontal");
        y = Input.GetAxisRaw("Vertical");
        if (player_status.Death || !player_controller_script.PermitAll)
        {
            return;
        }
        if(Hitting){
            time += Time.deltaTime;
            RollPermit = false;
            if(time > 1){
                RollPermit = true;
                Hitting = false;
            }
        }else{
            time = 0;
        }
        if(!anim.GetCurrentAnimatorStateInfo(0).IsName("Roll")){
            RollMode = false;
        }
        anim.SetBool("Grounded", ground_check_script.Ground);

        if (!PermitMove)
        {
            if(animation_name_manager_player_pro.move_animation_mode == AnimationNameManagerPlayerPro.MoveAnimationMode.Int){
                anim.SetInteger(animation_name_manager_player_pro.MoveAnimationKeyName, 0);
            }else{
                anim.SetBool(animation_name_manager_player_pro.MoveAnimationKeyName, false);
            }
        }
        if(x != 0 && y <= -1 && !RollMode && RollPermit)
        {
            player_controller_script.big_attack_or_store_audio_play_script.AudioReset();


            //���[���������B
            if (!player_status.BlockMode)
            {
                if (SpeedUpMode)
                {
                    rigid.velocity = new Vector2(RollUpSpeed * x * 0.03f, rigid.velocity.y);
                }
                else if(!SpeedUpMode)
                {
                    rigid.velocity = new Vector2(RollSpeed * x * 0.03f, rigid.velocity.y);
                }
                RollMode = true;
                anim.SetBool(animation_name_manager_player_pro.RollAnimationName, true);
                RollEvent();
            }
        }
        
        if (RollMode || !PermitMove || player_controller_script.StoreNow)
        {

            return;
        }

        if (Input.GetKeyDown(JumpKey) && 
        ground_check_script.Ground && !player_status.BlockMode &&
        !JumpNow)
        {
                //Jump
            rigid.velocity = (new Vector2(rigid.velocity.x, y * JumpFlap));
            Ypower = 1;
            player_controller_script.StoreReset();
            JumpOnce = true;
            JumpOnceEffect = false;
            CreateJumpEffect();
            // JumpSound.Play();
        }
        if(JumpOnce){
            JumpOnceTimeNow += Time.deltaTime;
            if(JumpOnceTimeNow > 1f){
                JumpOnce = false;
                JumpOnceTimeNow = 0;
            }
        }
        if(ground_check_script.Ground){
            rigid.sharedMaterial = null;
        }else{
            rigid.sharedMaterial = physics_material_2d;
        }
        if(JumpOnce && Input.GetKeyDown(JumpKey) && !JumpTwice){
            JumpOnceEffect = false;
            CreateJumpEffect();
            rigid.velocity = (new Vector2(rigid.velocity.x, y * JumpFlap));
            player_controller_script.StoreReset();
            // JumpSound.Play();
            JumpNow = true;
            JumpTwice = true;
        }
        if(ground_check_script.Ground && JumpTwice){
            JumpTwice = false;
        }

        if (!ground_check_script.Ground)
        {
            JumpNow = false;
            Ypower = -1;
        }
        if(JumpNow){
            CreateJumpEffect();
        }
        if (Input.GetKey("left shift") && ground_check_script.Ground && !player_status.SpecialAttackMode)
        {
            SpeedUpMode = true;
            speed = speedRunUp;
        }else if(Input.GetKey("left shift") && ground_check_script.Ground && player_status.SpecialAttackMode)
        {
            SpeedUpMode = true;
            speed = speedRunUp_SpecialMode;
        }
        if (Input.GetKeyUp("left shift") && !player_status.SpecialAttackMode)
        {
            SpeedUpMode = false;
            speed = speedInit;
        }else if(Input.GetKeyUp("left shift") && player_status.SpecialAttackMode)
        {
            SpeedUpMode = false;
            speed = speedSpecialInit;
        }
        // anim.SetFloat("AirSpeedY", Ypower);


    }


    // Update is called once per frame
    void FixedUpdate()
    {
        if (player_status.Death || !player_controller_script.PermitAll || RollMode)
        {
            return;
        }

        if(x != 0 && PermitStartMove)
        {
            this.transform.localScale = new Vector2(x * MyLocalScale.x, this.transform.localScale.y);
            if(animation_name_manager_player_pro.move_animation_mode == AnimationNameManagerPlayerPro.MoveAnimationMode.Int){
                anim.SetInteger(animation_name_manager_player_pro.MoveAnimationKeyName, 1);
            }else{
                anim.SetBool(animation_name_manager_player_pro.MoveAnimationKeyName, true);
            }
            Xpower = x * speed;
            lastX = x;
        }
        else
        {
            if(animation_name_manager_player_pro.move_animation_mode == AnimationNameManagerPlayerPro.MoveAnimationMode.Int){
                anim.SetInteger(animation_name_manager_player_pro.MoveAnimationKeyName, 0);
            }else{
                anim.SetBool(animation_name_manager_player_pro.MoveAnimationKeyName, false);
            }
            Xpower = 0;
        }

        if(x > 0){
            VectorX = 1;
        }else if(x < 0){
            VectorX = -1;
        }
        if(RollMode){
            if(this.transform.localScale.x < 0){
                VectorX = -1;
            }else if(this.transform.localScale.x > 0){
                VectorX = 1;
            }
        }
        if (player_status.BlockMode)
        {
            // rigid.velocity = Vector2.zero;
            return;
        }
        if (PermitMove && PermitStartMove)
        {
            rigid.velocity = new Vector2(Xpower, rigid.velocity.y);
        }
        else
        {
            Xpower = 0;
            x = 0;
            y = 0;
        }
    }

    void CreateJumpEffect(){
        if(!JumpOnceEffect){
            Instantiate(JumpEffect, JumpEffectPositionObject.transform.position, Quaternion.identity);
            JumpOnceEffect = true;
        }

    }

    IEnumerator DiscibeChangeWaiting()
    {
        yield return new WaitForSeconds(0.5f);
        rigid.collisionDetectionMode = CollisionDetectionMode2D.Discrete;
    }
    public void RollEvent()
    {
        //box_collider2d.isTrigger = true;
        this.gameObject.layer = LayerMask.NameToLayer("Roll");
        player_controller_script.StoreReset();
        player_controller_script.StorePermit = false;
        player_controller_script.StoreNow = false;
        player_controller_script.BlockPermit = false;

        player_status.NextAttackedNone = false;
        player_status.BlockDefenseHere = false;

        anim.SetBool(animation_name_manager_player_pro.StoreName, false);
    }
    public void RollReset()
    {
        //box_collider2d.isTrigger = false;
        RollMode = false;
        //StartCoroutine();
        player_controller_script.StorePermit = true;
        player_controller_script.StoreNow = false;
        player_controller_script.BlockPermit = true;
        
        player_status.NextAttackedNone = false;
        player_status.BlockDefenseHere = false;

        JumpNow = false;
        this.gameObject.layer = LayerMask.NameToLayer("Player");
    }
}
