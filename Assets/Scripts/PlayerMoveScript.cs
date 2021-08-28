using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveScript : MonoBehaviour
{
    public float x = 0;
    public float y = 0;
    float lastX = 0;
    public float VectorX = 0;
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

    public float SpeedIncrease;

    public GameObject GroudCheck;
    Rigidbody2D rigid;
    GroundCheckScript ground_check_script;
    Animator anim;
    GameControllerScript game_controller_script;
    BackgroundCameraMovement background_camera_move_script;
    PlayerSwordManControllerScript player_controller_script;
    PlayerStatus player_status;
    BoxCollider2D box_collider2d;
    public VariableJoystick joystick;
    public GameObject FloatFloor;


    bool once = false;

    bool SpeedUpMode = false;
    bool TouchEscapeMode = false;

    VectorFloatScript vector_float;

    public bool PermitMove = true;
    // Start is called before the first frame update
    void Start()
    {
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        anim = this.gameObject.GetComponent<Animator>();
        ground_check_script = GroudCheck.GetComponent<GroundCheckScript>();
        game_controller_script = GameObject.FindWithTag("GameController").GetComponent<GameControllerScript>();
        background_camera_move_script = game_controller_script.BackGroundCamera.GetComponent<BackgroundCameraMovement>();
        speedInit = speed;
        player_controller_script = this.gameObject.GetComponent<PlayerSwordManControllerScript>();
        player_status = this.gameObject.GetComponent<PlayerStatus>();
    }
    private void Update()
    {
        if(joystick == null)
        {
            joystick = GameObject.FindWithTag("Joystick").GetComponent<VariableJoystick>();
        }
        x = joystick.Horizontal;
        y = joystick.Vertical;
        float Absolute_value_x = Mathf.Abs(x);
        if (x > 0)
        {
            VectorX = 1;
        }
        else if(x < 0)
        {
            VectorX = -1;
        }

        if (player_controller_script.Dead || !player_controller_script.PermitAll || TouchEscapeMode)
        {
            return;
        }
        if (RollMode)
        {
            // player_controller_script.StoreReset();
            return;
        }
        
        if(!anim.GetCurrentAnimatorStateInfo(0).IsName("Roll")){
            RollMode = false;
        }
        anim.SetBool("Grounded", ground_check_script.Ground);

        if (player_controller_script.BlockMode && PermitMove)
        {
            rigid.AddForce(new Vector2(rigid.velocity.x, rigid.velocity.y));
        }
        if (!PermitMove)
        {
            anim.SetInteger("AnimState", 0);
        }
        if (player_controller_script.TouchEscape && !RollMode && !TouchEscapeMode)
        {
            player_controller_script.big_attack_or_store_audio_play_script.AudioReset();

            //���[��������B
            if (!player_controller_script.BlockMode)
            {
                rigid.velocity = new Vector2(10f * this.transform.localScale.x, rigid.velocity.y);
                //Destroy(this.gameObject.GetComponent<BoxCollider2D>());
                /*BoxCollider2D colider = this.gameObject.AddComponent<BoxCollider2D>();
                colider.size = SaveColliderInitSize;
                colider.offset = SaveColliderInitOffset;
                */
                anim.SetBool("Roll", true);
                
                RollEvent();
                player_controller_script.TouchReset();
                RollMode = true;
            }
            TouchEscapeMode = true;
        }
        if (RollMode || !PermitMove || player_controller_script.StoreNow)
        {
            return;
        }
        if (y > 0.3f && !JumpNow && ground_check_script.Ground && !player_controller_script.BlockMode)
        {
            //Jump
            rigid.velocity = (Vector2.up * JumpFlap);
            JumpNow = true;

            Ypower = 1;
            player_controller_script.StoreReset();
        }

        if (ground_check_script.Ground && JumpNow)
        {
            JumpNow = false;
            Ypower = -1;
        }
        if (Absolute_value_x >= 0.01f && ground_check_script.Ground && !player_status.SpecialAttackMode)
        {
            SpeedUpMode = true;
            speed = speedRunUp;
        }else if(Absolute_value_x >= 0.01f && ground_check_script.Ground && player_status.SpecialAttackMode)
        {
            SpeedUpMode = true;
            speed = speedRunUp_SpecialMode;
        }
        if (Absolute_value_x > 0 && Absolute_value_x < 0.01f && !player_status.SpecialAttackMode)
        {
            SpeedUpMode = false;
            speed = speedInit;
        }else if(Absolute_value_x > 0 && Absolute_value_x < 0.01f && player_status.SpecialAttackMode)
        {
            SpeedUpMode = false;
            speed = speedSpecialInit;
        }
        anim.SetFloat("AirSpeedY", Ypower);
    }


    // Update is called once per frame
    void FixedUpdate()
    {
        if (player_controller_script.Dead || !player_controller_script.PermitAll || RollMode)
        {
            return;
        }

        if(x != 0)
        {
            this.transform.localScale = new Vector2(VectorX, this.transform.localScale.y);
            anim.SetInteger("AnimState", 1);
            Xpower = VectorX * speed;
        }
        else
        {
            anim.SetInteger("AnimState", 0);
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
        if (player_controller_script.BlockMode)
        {
            //rigid.velocity = Vector2.zero;
            return;
        }
        if (PermitMove)
        {
            rigid.velocity = new Vector2(Xpower, rigid.velocity.y);
        }
        else
        {
            Xpower = 0;
            x = 0;
            y = 0;
        }
        if (rigid.velocity.x != 0 || rigid.velocity.y != 0)
        {
            background_camera_move_script.x = VectorX;
            background_camera_move_script.speed = speed;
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
        player_controller_script.AttackPermit = false;

        player_status.NextAttackedNone = false;
        player_status.BlockDefenseHere = false;

        anim.SetBool("Store", false);
        Debug.Log("RollEventNow!!!!");
    }
    public void RollReset()
    {
        this.gameObject.layer = LayerMask.NameToLayer("Player");
        Debug.Log("PlayerLayer: " + this.gameObject.layer.ToString());
        //box_collider2d.isTrigger = false;
        RollMode = false;
        //StartCoroutine(TouchEscapeModeFalse());
        TouchEscapeMode = false;
        //StartCoroutine();
        player_controller_script.StorePermit = true;
        player_controller_script.StoreNow = false;
        player_controller_script.BlockPermit = true;
        player_controller_script.AttackPermit = true;
        // player_controller_script.StoreReset();
        
        player_status.NextAttackedNone = false;
        player_status.BlockDefenseHere = false;

        JumpNow = false;
        Debug.Log("RollReset!!!!");
    }

    private IEnumerator TouchEscapeModeFalse()
    {
        yield return new WaitForSeconds(0.05f);
        TouchEscapeMode = false;
    }
}
