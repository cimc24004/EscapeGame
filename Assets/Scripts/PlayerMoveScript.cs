using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveScript : MonoBehaviour
{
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


    bool once = false;

    bool SpeedUpMode = false;

    Vector2 SaveColliderInitSize;
    Vector2 SaveColliderInitOffset;

    public KeyCode JumpKey;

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
        box_collider2d = this.gameObject.GetComponent<BoxCollider2D>();
        SaveColliderInitSize = this.gameObject.GetComponent<BoxCollider2D>().size;
        SaveColliderInitOffset = this.gameObject.GetComponent<BoxCollider2D>().offset;
    }
    private void Update()
    {
        x = Input.GetAxisRaw("Horizontal");
        y = Input.GetAxisRaw("Vertical");

        if (player_controller_script.Dead || !player_controller_script.PermitAll)
        {
            return;
        }

        anim.SetBool("Grounded", ground_check_script.Ground);

        if (player_controller_script.BlockMode && PermitMove)
        {
            rigid.AddForce(Vector2.down * (JumpFlap / 1.5f));
        }
        if (!PermitMove)
        {
            anim.SetInteger("AnimState", 0);
        }
        if(x != 0 && y <= -1 && !RollMode)
        {
            player_controller_script.big_attack_or_store_audio_play_script.AudioReset();


            //ƒ[ƒ‹‰ñ”ð‚·‚éB
            if (!player_controller_script.BlockMode)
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
                /*
                Destroy(this.gameObject.GetComponent<BoxCollider2D>());
                BoxCollider2D colider = this.gameObject.AddComponent<BoxCollider2D>();
                colider.size = SaveColliderInitSize;
                colider.offset = SaveColliderInitOffset;
                */
                anim.SetBool("Roll", true);
                RollEvent();
            }
        }
        if (RollMode || !PermitMove || player_controller_script.StoreNow)
        {

            return;
        }

        if (Input.GetKey(JumpKey) && 
        ground_check_script.Ground && !player_controller_script.BlockMode &&
        !JumpNow)
        {
                //Jump
            rigid.AddForce(new Vector2(0, y * JumpFlap));
            JumpNow = true;
            Ypower = 1;
            player_controller_script.StoreReset();
        }
        if (!ground_check_script.Ground && JumpNow)
        {
            JumpNow = false;
        }
        if (!ground_check_script.Ground)
        {
            Ypower = -1;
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
            this.transform.localScale = new Vector2(x, this.transform.localScale.y);
            anim.SetInteger("AnimState", 1);
            Xpower = x * speed;
            lastX = x;
        }
        else
        {
            anim.SetInteger("AnimState", 0);
            Xpower = 0;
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
            background_camera_move_script.x = x;
            background_camera_move_script.speed = 0.0595f * Time.deltaTime;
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
        anim.SetBool("Store", false);
    }
    public void RollReset()
    {
        //box_collider2d.isTrigger = false;
        RollMode = false;
        //StartCoroutine();
        player_controller_script.StorePermit = true;
        player_controller_script.StoreNow = false;
        player_controller_script.BlockPermit = true;
        // player_controller_script.StoreReset();
        JumpNow = false;
        this.gameObject.layer = LayerMask.NameToLayer("Player");
    }
}
