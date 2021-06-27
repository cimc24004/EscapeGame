using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveScript : MonoBehaviour
{
    float x = 0;
    float y = 0;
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
    PlayerControllerScript player_controller_script;
    PlayerStatus player_status;
    BoxCollider2D box_collider2d;
    public VariableJoystick joystick;

    bool once = false;

    bool SpeedUpMode = false;
    bool TouchEscapeMode = false;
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
    }
    private void Update()
    {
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
            return;
        }
        anim.SetBool("Grounded", ground_check_script.Ground);
        if (player_controller_script.BlockMode)
        {
            rigid.AddForce(Vector2.down * (JumpFlap / 1.5f));
        }
        if(player_controller_script.TouchEscape && !RollMode && !TouchEscapeMode)
        {
            //ロール回避する。
            if (!player_controller_script.BlockMode)
            {
                if (SpeedUpMode)
                {
<<<<<<< HEAD
                    rigid.AddForce(Vector2.right * RollUpSpeed * this.transform.localScale.x);
                }
                else if(!SpeedUpMode)
                {
                    rigid.AddForce(Vector2.right * RollSpeed * this.transform.localScale.x);
=======
                    rigid.velocity = new Vector2(RollUpSpeed * x * Time.deltaTime, rigid.velocity.y);
                }
                else if(!SpeedUpMode)
                {
                    rigid.velocity = new Vector2(RollSpeed * x * Time.deltaTime, rigid.velocity.y);
>>>>>>> edit
                }
                RollMode = true;
                anim.SetBool("Roll", true);
                RollEvent();
<<<<<<< HEAD
                player_controller_script.TouchReset();
                RollMode = true;
=======
>>>>>>> edit
            }
            TouchEscapeMode = true;
        }
<<<<<<< HEAD

        if (y > 0.3f && JumpNow == false && ground_check_script.Ground && !player_controller_script.BlockMode)
=======
        if (RollMode)
        {

            return;
        }
        if (Input.GetButtonDown("Jump") && ground_check_script.Ground && !player_controller_script.BlockMode)
>>>>>>> edit
        {
            //ジャンプ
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


        if (x != 0)
        {
            this.transform.localScale = new Vector2(VectorX, this.transform.localScale.y);
            anim.SetInteger("AnimState", 1);
            Xpower = VectorX * speed;
            //lastX = x;

            //background_camera_move_script.BackGroundCameraMovement(x, y, speed - 0.5f);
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
<<<<<<< HEAD
        StartCoroutine(TouchEscapeModeFalse());
=======
        //StartCoroutine();
>>>>>>> edit
        this.gameObject.layer = LayerMask.NameToLayer("Player");
    }

    private IEnumerator TouchEscapeModeFalse()
    {
        yield return new WaitForSeconds(0.05f);
        TouchEscapeMode = false;
    }
}
