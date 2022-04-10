using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
public class SamuraiBossMoveScript : SerializedMonoBehaviour
{
    public bool MoveMode = true;

    private GameObject Player;

    private Rigidbody2D rigid;
    private Animator anim;

    [HideInInspector]
    public int PlusOrMinusPlayer;

    public float InitSpeed;
    public float speed;

    public bool Jump;

    public float JumpFlap;

    float initSpeed;

    public bool WalkNow = false;

    public GroundCheckScript ground_check;

    Vector2 DefaultLocalScale;


    SamuraiBossController samurai_boss_controller;
    // Start is called before the first frame update
    void Start()
    {
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        anim = this.gameObject.GetComponent<Animator>();
        Player = GameObject.FindWithTag("Player");
        DefaultLocalScale = this.transform.localScale;
        samurai_boss_controller = this.gameObject.GetComponent<SamuraiBossController>();
        InitSpeed = speed;
    }

    // Update is called once per frame
    void Update()
    {
        if(this.transform.position.x - Player.transform.position.x > 0){
            PlusOrMinusPlayer = -1;
        }else if(this.transform.position.x - Player.transform.position.x < 0){
            PlusOrMinusPlayer = 1;
        }
        this.transform.localScale = new Vector2(PlusOrMinusPlayer * DefaultLocalScale.x, DefaultLocalScale.y);
        if(MoveMode){
            WalkNow = true;
            rigid.velocity = new Vector2(speed * PlusOrMinusPlayer, rigid.velocity.y);

        }else{
            WalkNow = false;
        }
        if(Jump && ground_check.Ground){
            rigid.velocity = new Vector2(rigid.velocity.x, JumpFlap);
            WalkNow = false;
            Jump = false;
        }
        // if(!ground_check.Ground){
        //     samurai_boss_controller.ResetAttacks();
        //     samurai_boss_controller.AttackPermit = true;
        // }
        anim.SetBool("Walk", WalkNow);
        anim.SetBool("Grounded", ground_check.Ground);
    }
}
