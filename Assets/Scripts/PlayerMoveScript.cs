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
    PlayerControllerScript player_controller_script;
    PlayerStatus player_status;
    BoxCollider2D box_collider2d;
    public GameObject FloatFloor;

    bool once = false;

    bool SpeedUpMode = false;

    Vector2 SaveColliderInitSize;
    Vector2 SaveColliderInitOffset;

    public KeyCode JumpKey;
    public KeyCode DownKey;

    VectorFloatScript vector_float;
    // Start is called before the first frame update
    void Start()
    {
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        anim = this.gameObject.GetComponent<Animator>();
        ground_check_script = GroudCheck.GetComponent<GroundCheckScript>();
        game_controller_script = GameObject.FindWithTag("GameController").GetComponent<GameControllerScript>();
        background_camera_move_script = game_controller_script.BackGroundCamera.GetComponent<BackgroundCameraMovement>();
        speedInit = speed;
        player_controller_script = this.gameObject.GetComponent<PlayerControllerScript>();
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

        if (player_controller_script.BlockMode)
        {
            rigid.AddForce(Vector2.down * (JumpFlap / 1.5f));
        }
        if(x != 0 && y <= -1 && !RollMode)
        {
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
                Destroy(this.gameObject.GetComponent<BoxCollider2D>());
                BoxCollider2D colider = this.gameObject.AddComponent<BoxCollider2D>();
                colider.size = SaveColliderInitSize;
                colider.offset = SaveColliderInitOffset;
                anim.SetBool("Roll", true);
                RollEvent();
            }
        }
        if (RollMode)
        {

            return;
        }
        if (ground_check_script.PermitDownFromFloor)
        {
            if (Input.GetKeyDown(DownKey))
            {
                //FloatFloor.GetComponent<PlatformEffector2D>().enabled = false;
                //FloatFloor.GetComponent<PlatformEffector2D>().surfaceArc = 0;
                //FloatFloor.GetComponent<BoxCollider2D>().isTrigger = ;
                //ground_check_script.KeyDownFloor = true;
                rigid.AddForce(Vector2.down * JumpFlap);
            }
            ground_check_script.KeyDownFloor = false;
        }
        if (Input.GetKey(JumpKey) && 
        ground_check_script.Ground && !player_controller_script.BlockMode &&
        !JumpNow)
        {
                //Jump
                rigid.AddForce(Vector2.up * JumpFlap);
                JumpNow = true;
                Ypower = 1;

        }
        if (JumpNow && !ground_check_script.Ground) {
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
            rigid.velocity = Vector2.zero;
            return;
        }

        rigid.velocity = new Vector2(Xpower, rigid.velocity.y);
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
    }
    public void RollReset()
    {
        //box_collider2d.isTrigger = false;
        RollMode = false;
        //StartCoroutine();
        this.gameObject.layer = LayerMask.NameToLayer("Player");
    }
}
