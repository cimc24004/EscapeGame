using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class EnemyBossSimilarPlayerMoveScript : MonoBehaviour
{
    public static EnemyBossSimilarPlayerMoveScript enemy_boss_similar_player;
    EnemyBossSimilarPlayerControllerScript enemy_boss_controller;
    PlayerMoveScript player_move;
    PlayerGunManMoveScript gun_man_player_move;
    Rigidbody2D rigid;
    Animator anim;
    GroundCheckScript GroundCheckScript;

    public GameObject Player;
    public GameObject GroundCheckObj;


    public float JumpFlap;

    public float speed;
    public float IncreaseSpeed;
    private float InitSpeed;

    public bool MoveMode;
    public bool JumpMode;
    public bool RunMode;
    public bool WalkMode;
    public bool RollGoMode;

    public bool RollMode;

    public bool RollSpeedUpMode;

    public float PermitJumpTime;
    //public bool AttackMode;

    float PlayerToEnemy;
    float x;
    public float RunX;
    public float RollUpSpeed;
    public float RollSpeed;
    float Ypower;


    float TimeGet;
    float TimeGet2;

    float MeForTarget_distance;

    bool JumpGet = false;

    public bool KeyMove = true;

    Vector2 MyLocalScale;

    ChaseToPlayer chase_to_player;

    public bool PermitMove = true;
    private void Awake()
    {
        enemy_boss_similar_player = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        MyLocalScale = new Vector2(Mathf.Abs(this.transform.localScale.x), Mathf.Abs(this.transform.localScale.y));
        rigid = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        GroundCheckScript = GroundCheckObj.GetComponent<GroundCheckScript>();
        enemy_boss_controller = this.gameObject.GetComponent<EnemyBossSimilarPlayerControllerScript>();
        InitSpeed = speed;
        player_move = Player.GetComponent<PlayerMoveScript>();
        gun_man_player_move = Player.GetComponent<PlayerGunManMoveScript>();
        chase_to_player = this.gameObject.GetComponent<ChaseToPlayer>();
   }

    // Update is called once per frame
    void Update()
    {
        if(Player == null)
        {
            Player = GameObject.FindWithTag("Player");
        }
        if (enemy_boss_controller.Dead || !enemy_boss_controller.PermitAll)
        {
            return;
        }
        PlayerToEnemy = Player.transform.position.x - this.transform.position.x;
        MeForTarget_distance = Vector2.Distance(this.transform.position, Player.transform.position);
        TimeGet += Time.deltaTime;



        if (enemy_boss_controller.BlockMode)
        {
            return;
        }
        
        if (PlayerToEnemy <= -0.1f)
        {
            this.transform.localScale = new Vector2(-1 * MyLocalScale.x, this.transform.localScale.y);
            x = -1;
            RunX = 1;

        }
        else if (PlayerToEnemy >= 0.1f)
        {
            this.transform.localScale = new Vector2(1 * MyLocalScale.x, this.transform.localScale.y);
            x = 1;
            RunX = 1;

        }
        if (RollGoMode && RollMode == false)
        {
            if (RollSpeedUpMode)
            {
                rigid.AddForce(Vector2.right * RollUpSpeed * x);
            }
            else
            {
                rigid.AddForce(Vector2.right * RollSpeed * x);
            }
            anim.SetBool("Roll", true);
            RollEvent();

            RollMode = true;

        }
        if (RollMode)
        {
            return;
        }
        if (rigid.velocity.x == 0)
        {
            RunX = 0;
        }

        if (JumpGet)
        {
            TimeGet += Time.deltaTime;
            if (TimeGet > PermitJumpTime)
            {
                rigid.AddForce(Vector2.up * JumpFlap);
                Ypower = 1;
                TimeGet = 0;
                JumpGet = false;
            }
        }


        if (JumpMode && GroundCheckScript.Ground && !enemy_boss_controller.BlockMode)
        {
            if(player_move != null)
            {
                if (player_move.JumpNow)
                {
                    JumpGet = true;
                }
            }
            else if(gun_man_player_move != null)
            {
                if (gun_man_player_move.JumpNow)
                {
                    JumpGet = true;
                }
            }


        }
        if (!GroundCheckScript.Ground)
        {
            Ypower = -1;
        }
        if (!MoveMode)
        {
            speed = 0;
        }

        if(MeForTarget_distance > 3)
        {
            RunMode = true;
            WalkMode = false;
        }
        else
        {
            
            TimeGet2 += Time.deltaTime;
            if (TimeGet2 > 1 && !RollGoMode && !RollMode)
            {
                int r = Random.Range(1, 2);
                if (r == 1)
                {
                    RollGoMode = true;
                }
                TimeGet2 = 0;
            }
            RunMode = false;
            WalkMode = true;
        }
        if(chase_to_player != null){    
            Debug.Log("ChaseToPlayerScriptはあります！！！");
            if(Mathf.Abs(PlayerToEnemy) > chase_to_player.MoveRange){
                Debug.Log("PlayerToEnemy > chase_to_player.MoveRange");
                RunMode = false;
                WalkMode = false;
                PermitMove = false;
            }else{
                PermitMove = true;
            }
        }
        if (MeForTarget_distance < 3 && MoveMode)
        {
                JumpMode = true;
        }

        if (MeForTarget_distance > 1 && MoveMode && !enemy_boss_controller.BlockMode)
        {
            if (WalkMode)
            {
                speed = InitSpeed;
            }else if (RunMode)
            {
                speed = IncreaseSpeed;
            }

        }
        else if(MeForTarget_distance < 1 && MoveMode)
        {
            speed = 0;
        }

        anim.SetBool("Grounded", GroundCheckScript.Ground);
        if(PermitMove){
            anim.SetFloat("AirSpeedY", Ypower);
        }else{
            RunX = 0;
        }
            anim.SetInteger("AnimState", (int)RunX);
    }

    private void FixedUpdate() {
        if(PermitMove){
            rigid.velocity = new Vector2(x * speed, rigid.velocity.y);
        }else{
            rigid.velocity = new Vector2(0, rigid.velocity.y);
        }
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
        RollGoMode = false;
        this.gameObject.layer = LayerMask.NameToLayer("Enemy");
    }
}
