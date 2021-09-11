using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Kngiht_1_EnemyMoveScript : MonoBehaviour
{
    float EnemyToPlayer;
    public bool Jump;

    public float StopDistance;
    public float speed;
    public float SpeedUpJump;

    float speedNow;
    public float InitSpeed;
    public float JumpFlap;


    GameObject Player;

    Rigidbody2D rigid;

    Animator anim;

    GroundCheckScript ground_check_script;

    Knight_1_Enemy_Controller enemy_1_controller;

    float Vector;


    public bool JumpNow;

    public bool JumpPermit = true;

    public bool MovePermit = true;

    public float VectorEnemyToPlayer = 0;

    public float InitVectorEnemyToPlayer = 0;

    // Start is called before the first frame update
    void Start()
    {
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        anim = this.gameObject.GetComponent<Animator>();
        enemy_1_controller = this.gameObject.GetComponent<Knight_1_Enemy_Controller>();
        ground_check_script = enemy_1_controller.GroundCheck.GetComponent<GroundCheckScript>();
        Player = GameObject.FindWithTag("Player");
        InitSpeed = speed;
        InitVectorEnemyToPlayer = VectorEnemyToPlayer;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        EnemyToPlayer = Player.transform.position.x - this.transform.position.x;
        if(EnemyToPlayer > VectorEnemyToPlayer){
            Vector = 1;
            this.transform.localScale = new Vector2(1, this.transform.localScale.y);
        }else if(EnemyToPlayer < -VectorEnemyToPlayer){
            Vector = -1;
            this.transform.localScale = new Vector2(-1, this.transform.localScale.y);
        }
        if(MovePermit){
            if(Vector2.Distance(this.transform.position, Player.transform.position) > StopDistance){
                rigid.velocity = new Vector2(speed * Vector, rigid.velocity.y);
                anim.SetBool("Walk", true);
            }else{
                rigid.velocity = new Vector2(0, rigid.velocity.y);
                anim.SetBool("Walk", false);
            }
        }

        if(JumpPermit){
            if(Jump && ground_check_script.Ground){
                anim.SetTrigger("Jump");
                speedNow = SpeedUpJump;
                rigid.velocity = (new Vector2(speedNow * this.transform.localScale.x, JumpFlap));
                JumpNow = true;
                enemy_1_controller.AttackDownGo = true;
                Debug.Log("Jump && ground_check_script.Ground");
                Jump  = false;
            }else if(Jump && !ground_check_script.Ground){
                JumpNow = false;
                speedNow = InitSpeed;
                enemy_1_controller.AttackDownGo = false;
            }
        }
        if(Jump == true){
            enemy_1_controller.ResetAttacks();
            MovePermit = false;
        }else{
            MovePermit = true;
        }
        anim.SetBool("Grounded", ground_check_script.Ground);
    }


}
