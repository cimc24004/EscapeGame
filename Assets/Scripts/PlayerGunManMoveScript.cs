using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGunManMoveScript : MonoBehaviour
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

    public float VectorX;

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
    PlayerGunManControllerScript player_controller_script;
    PlayerStatusGunMan player_status;
    BoxCollider2D box_collider2d;

    bool SpeedUpMode = false;

    Vector2 SaveColliderInitSize;
    Vector2 SaveColliderInitOffset;


    VectorFloatScript vector_float;

    PlayerGunManControllerScript.PlayerWeaponMode player_weapon_mode;

    bool once = false;

    public bool TouchEscapeMode;

    public VariableJoystick joystick;

    // Start is called before the first frame update
    void Start()
    {

        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        anim = this.gameObject.GetComponent<Animator>();
        ground_check_script = GroudCheck.GetComponent<GroundCheckScript>();
        game_controller_script = GameObject.FindWithTag("GameController").GetComponent<GameControllerScript>();
        background_camera_move_script = game_controller_script.BackGroundCamera.GetComponent<BackgroundCameraMovement>();
        speedInit = speed;
        player_controller_script = this.gameObject.GetComponent<PlayerGunManControllerScript>();
        player_status = this.gameObject.GetComponent<PlayerStatusGunMan>();
        box_collider2d = this.gameObject.GetComponent<BoxCollider2D>();
        SaveColliderInitSize = this.gameObject.GetComponent<BoxCollider2D>().size;
        SaveColliderInitOffset = this.gameObject.GetComponent<BoxCollider2D>().offset;
    }
    private void Update()
    {
        if (joystick == null)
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
        else if (x < 0)
        {
            VectorX = -1;
        }

        if (player_controller_script.Dead || !player_controller_script.PermitAll || TouchEscapeMode)
        {
            return;
        }
        player_weapon_mode = player_controller_script.player_weapon_mode;
        anim.SetBool("Grounded", ground_check_script.Ground);

        if (player_controller_script.TouchEscape && !RollMode && !TouchEscapeMode)
        {
            //ƒ[ƒ‹‰ñ”ð‚·‚éB
            if (SpeedUpMode)
            {
                rigid.velocity = new Vector2(RollUpSpeed * x * 0.03f, rigid.velocity.y);
            }
            else if (!SpeedUpMode)
            {
                rigid.velocity = new Vector2(RollSpeed * x * 0.03f, rigid.velocity.y);
            }
            RollMode = true;
            //“§‚«’Ê‚è‚ð–h‚®‚½‚ß‚ÌÄ¶
            if (once)
            {
                Destroy(this.gameObject.GetComponent<BoxCollider2D>());
                /*BoxCollider2D colider = this.gameObject.AddComponent<BoxCollider2D>();
                colider.size = SaveColliderInitSize;
                colider.offset = SaveColliderInitOffset;
                */
                once = true;
            }

            anim.SetBool("Roll", true);
            RollEvent();
            player_controller_script.TouchReset();
        }
        if (RollMode)
        {

            return;
        }
        if (y > 0.3f && JumpNow == false && ground_check_script.Ground)
        {
            //Jump
            rigid.AddForce(Vector2.up * JumpFlap);
            JumpNow = true;
            Ypower = 1;

        }
        if (JumpNow && !ground_check_script.Ground)
        {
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
        }
        else if (Absolute_value_x >= 0.01f && ground_check_script.Ground && player_status.SpecialAttackMode)
        {
            SpeedUpMode = true;
            speed = speedRunUp_SpecialMode;
        }
        if (Absolute_value_x > 0 && Absolute_value_x < 0.01f && !player_status.SpecialAttackMode)
        {
            SpeedUpMode = false;
            speed = speedInit;
        }
        else if (Absolute_value_x > 0 && Absolute_value_x < 0.01f && player_status.SpecialAttackMode)
        {
            SpeedUpMode = false;
            speed = speedSpecialInit;
        }
        //anim.SetFloat("AirSpeedY", Ypower);

        if (x != 0)
        {
            anim.SetBool("Move", true);
            if (player_weapon_mode == PlayerGunManControllerScript.PlayerWeaponMode.GunHold)
            {
                anim.SetBool("GunHoldRun", true);
                //player_controller_script.GunHold = false;
            }
            else if (player_weapon_mode == PlayerGunManControllerScript.PlayerWeaponMode.None)
            {
                anim.SetBool("GunHoldRun", false);
            }
        }
        else
        {
            anim.SetBool("Move", false);
            anim.SetBool("GunHoldRun", false);
        }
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
            this.transform.localScale = new Vector2(x, this.transform.localScale.y);

            Xpower = x * speed;
            lastX = x;
        }
        else
        {
            Xpower = 0;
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
        once = false;
        //StartCoroutine();
        this.gameObject.layer = LayerMask.NameToLayer("Player");
    }
}
