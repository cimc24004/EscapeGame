using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class KingBossMoveScript : MonoBehaviour
{
    //Objects
    GameObject GroundCheck;

    public GameObject TeleportingAudioObject;
    
    //Component
    Rigidbody2D rigid;
    Animator animator;

    //Class
    GroundCheckScript ground_check_script;
    KingBossControllerScript king_boss_controller;

    KingBossStatusScript king_boss_status;

    //variable
    public bool MoveMode;
    
    Vector2 MyLocalScale;
    GameObject Player;

    float X;

    public float speed;

    public bool Teleport;

    public GameObject TelePortingObject;

    bool once = false;

    public float TeleportingMoveDistanceToPlayer;
    public float TeleporingSpeed;
    public float TeleportingMovingRangeMax;
    public float TeleportingDestroyWhileTime;
    
    public float TeleportingObjectCreateWhileTime;
    float time_teleporting_while;
    float get_once_forward_x = 0;
    // Start is called before the first frame update
    void Start()
    {
        GroundCheck = this.gameObject.transform.Find("GroundCheck").gameObject;
        king_boss_controller = this.gameObject.GetComponent<KingBossControllerScript>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        animator = this.gameObject.GetComponent<Animator>();
        ground_check_script = GroundCheck.GetComponent<GroundCheckScript>();
        Player = GameObject.FindWithTag("Player");
        X = -1;
        king_boss_status = this.gameObject.GetComponent<KingBossStatusScript>();
        MyLocalScale = new Vector2(Mathf.Abs(this.transform.localScale.x), Mathf.Abs(this.transform.localScale.y));
    }

    // Update is called once per frame
    void Update()
    {
        if(Player == null){
            Player = GameObject.FindWithTag("Player");
        }
        time_teleporting_while += Time.deltaTime;
        // TelepotingMovingRangeNow = Player.transform.position.x;
        if(Player.transform.position.x - this.transform.position.x > 0.1f){
            X = 1;
        }else if(Player.transform.position.x - this.transform.position.x < -0.1f){
            X = -1;
        }
        if(!ground_check_script.Ground){

        }
        this.transform.localScale = new Vector2(X * MyLocalScale.x, MyLocalScale.y);
        if(MoveMode){
            rigid.velocity = new Vector2(X * speed, rigid.velocity.y);
        }else{
            rigid.velocity = new Vector2(0, 0);
        }
        if(Mathf.Abs(this.transform.position.x - Player.transform.position.x) > TeleportingMoveDistanceToPlayer){
            Teleport = true;
        }

        if(Teleport){
            king_boss_controller.AttackPermit = false;
            king_boss_controller.ResetAttacks();
            animator.SetTrigger("Teleport");
            if(!once){
                get_once_forward_x = X;
                once = true;
            }
            rigid.velocity = new Vector2(TeleporingSpeed * get_once_forward_x, rigid.velocity.y);
            king_boss_status.AttackedPermit = false;
            if(time_teleporting_while > TeleportingObjectCreateWhileTime){
                TeleportingKingBossCreatePrefab();
                time_teleporting_while = 0;
            }
            if(Mathf.Abs((this.transform.position.x - Player.transform.position.x) + (get_once_forward_x * -2)) < TeleportingMovingRangeMax){
                Teleport = false;
            }
        }else{
            king_boss_status.AttackedPermit = true;
            king_boss_controller.AttackPermit = true;
            time_teleporting_while = 0;
            once = false;
        }
        animator.SetBool("Run", MoveMode);
        animator.SetBool("Ground", ground_check_script.Ground);
    }

    private void TeleportingKingBossCreatePrefab(){

        GameObject tele_g = Instantiate(TelePortingObject, this.transform.position, Quaternion.identity);
        tele_g.transform.localScale = new Vector2(this.transform.localScale.x, this.transform.localScale.y);
        tele_g.GetComponent<TeleportingKingBoss>().Destroyspeed = TeleportingDestroyWhileTime;
        tele_g.GetComponent<TeleportingKingBoss>().TeleportingSoundObject = TeleportingAudioObject;
    }
}
