using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChaseToPlayer : MonoBehaviour
{
    Animator anim;
    GameObject Player;
    public float speed;
    public float InitSpeed;

    public bool TurnSprite;
    private float rad;
    private Vector2 Position;
    Rigidbody2D rigid;
    public bool WalkMode;
    public bool GroundMode;

    Vector2 DefaultLocalScale;
    public bool PermitAnimationMove = true;
    Vector2 Forwards;

    GameObject GroundCheck;
    GroundCheckScript ground_check_script;

    EnemyAnimationChange enemy_animation_change;
    EnemyAttackColliderOnScript enemy_attack_colider_on_script;

    public bool Fly;
    public bool StopExist;

    public float MoveRange = 5;

    public float StopRange = 1;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        Player = GameObject.FindWithTag("Player");
        rigid = GetComponent<Rigidbody2D>();
        if(!Fly){
            GroundCheck = this.gameObject.transform.Find("GroundCheck").gameObject;

            if(GroundCheck == null)
            {
            }
            ground_check_script = GroundCheck.GetComponent<GroundCheckScript>();
        }
        DefaultLocalScale = new Vector2(Mathf.Abs(this.transform.localScale.x), Mathf.Abs(this.transform.localScale.y));

        enemy_animation_change = this.gameObject.GetComponent<EnemyAnimationChange>();
        InitSpeed = speed;
        enemy_attack_colider_on_script = this.gameObject.GetComponent<EnemyAttackColliderOnScript>();

    }
    // Update is called once per frame
    void Update()
    {
        
        if(!Fly){
            GroundMode = ground_check_script.Ground;
        }
        if(Player == null)
        {
            Player = GameObject.FindWithTag("Player");
        }
        Debug.Log("EnemyToPlayer: " + (Player.transform.position.x - this.transform.position.x));
        if (Player.transform.position.x - this.transform.position.x < 0)
        {
            if(!TurnSprite){
                this.transform.localScale = new Vector3(DefaultLocalScale.x * -1, this.transform.localScale.y, 1);
            }else{
                this.transform.localScale = new Vector3(DefaultLocalScale.x * 1, this.transform.localScale.y, 1);
            }
        }
        else if (Player.transform.position.x - this.transform.position.x > 0)
        {
            if(!TurnSprite){
                this.transform.localScale = new Vector3(DefaultLocalScale.x * 1, this.transform.localScale.y, 1);
            }else{
                this.transform.localScale = new Vector3(DefaultLocalScale.x * -1, this.transform.localScale.y, 1);
            }
        }
        if (!WalkMode)
        {
            StartCoroutine(WalkModeTrue());
            //
        }
        rigid.WakeUp();
        if(enemy_attack_colider_on_script != null){
            if(enemy_attack_colider_on_script.OnColliderRange >= Mathf.Abs(this.transform.position.x - Player.transform.position.x)){
                enemy_attack_colider_on_script.AttackOn = true;
                // return;
            }else{
            }
        }
        if(Mathf.Abs(this.transform.position.x - Player.transform.position.x) <= MoveRange && Mathf.Abs(this.transform.position.x - Player.transform.position.x) >= StopRange && WalkMode)
        {
            PermitAnimationMove = true;
            // if (Mathf.Abs(Player.transform.position.y - this.transform.position.y) >= 0.1 && Mathf.Abs(Player.transform.position.y - this.transform.position.y) <= 1)
            // {
                if (Player.transform.position.x - this.transform.position.x < 0)
                {
                    Forwards = new Vector2(-1 * speed, rigid.velocity.y);
                }
                else if (Player.transform.position.x - this.transform.position.x > 0)
                {
                    Forwards = new Vector2(1 * speed, rigid.velocity.y);
                }
                anim.SetBool("Walk", true);
                if(StopExist){
                    anim.SetBool("Stop", false);
                }
            // }

            // if(Mathf.Abs(Player.transform.position.y - this.transform.position.y) <= 0.6f){
            //     speed = 0;
            // }else if(Mathf.Abs(Player.transform.position.y - this.transform.position.y) > 0.6f){
            //     Debug.Log("speedInitうするうう");
            //     speed = InitSpeed;
            // }


        }
        else if( Mathf.Abs(this.transform.position.x - Player.transform.position.x) < StopRange || Mathf.Abs(this.transform.position.x - Player.transform.position.x) > MoveRange)
        {
            // PermitAnimationMove = false;
            anim.SetBool("Walk", false);
            if(StopExist){
                anim.SetBool("Stop", true);
            }
            Forwards = Vector2.zero;
        }

        if (WalkMode && GroundMode || Fly && PermitAnimationMove)
        {
            rigid.velocity = Forwards;
            if(enemy_animation_change == null)
            {
            }
        }
        if(!PermitAnimationMove){
            rigid.velocity = Vector2.zero;
            WalkMode = false;
        }
    }
    private IEnumerator WalkModeTrue()
    {
        yield return new WaitForSeconds(1f);
        WalkMode = true;

    }

}
