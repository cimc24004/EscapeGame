using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using DG.Tweening;
public class HeroKnight_2_Move : MonoBehaviour
{

    private Tween tween;
    public bool Grounded;
    public bool MoveMode;
    public GroundCheckScript ground_check_script;
    public float MoveSpeed = 3;
    [HideInInspector]
    public float PlayerToMineX;
    public int DirectionX = 1;
    public bool JumpMode;
    public float MineToPlayerDistance;
    private float JumpModeMeasureTime;
    private float JumpStartTimeNow;
    private GameObject Player;
    private Rigidbody2D rigid;
    private Animator anim;
    private Vector2 DefaultLocalScale;

    private float DefaultGravityScale;
    private HeroKnight_2_Controller hero_knight2_controller;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        anim = this.gameObject.GetComponent<Animator>();
        DefaultLocalScale = this.gameObject.transform.localScale;
        hero_knight2_controller = this.gameObject.GetComponent<HeroKnight_2_Controller>();
        DefaultGravityScale = rigid.gravityScale;
    }

    // Update is called once per frame
    void Update()
    {
        PlayerToMineX = Player.transform.position.x - this.transform.position.x;
        if(PlayerToMineX > 0){
            DirectionX = 1;
        }else if(PlayerToMineX < 0){
            DirectionX = -1;
        }
        Grounded = ground_check_script.Ground;
        MineToPlayerDistance = Vector2.Distance(this.transform.position, Player.transform.position);
        if(MoveMode){
            rigid.velocity = new Vector2(DirectionX * MoveSpeed, 0);
            if(MineToPlayerDistance < (hero_knight2_controller.MoveRange)){
                JumpStartTimeNow += Time.deltaTime;
                if(JumpStartTimeNow > 1.5f){
                    Jump();
                    JumpStartTimeNow = 0;
                }
            }else{
                // JumpStartTimeNow = 0;
            }
        }else{
                JumpStartTimeNow = 0;
        }

        if(JumpMode){
            JumpModeMeasureTime += Time.deltaTime;
            if(JumpModeMeasureTime > 0.3f){
                if(ground_check_script.Ground){
                    JumpMode = false;
                    JumpModeMeasureTime = 0;
                }
            }
        }else{
           rigid.gravityScale = DefaultGravityScale;
        }

        this.transform.localScale = new Vector2(DefaultLocalScale.x * DirectionX * -1, DefaultLocalScale.y);
        anim.SetBool("Run", MoveMode);
        anim.SetBool("Grounded", Grounded);
    }

    [Button]
    public void Jump(){
        if(Grounded){
           anim.SetTrigger("Jump");
           float PlayerToMineOne = Mathf.Clamp(this.transform.position.x - Player.transform.position.x, 1, 2);
           tween = rigid.DOJump(new Vector2(Player.transform.position.x + (DirectionX), Player.transform.position.y), 3f, 1, 1).SetEase(Ease.Linear);
           rigid.gravityScale = 1;
           JumpMode = true;
        }
        
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if(!ground_check_script.Ground){
            tween.Kill();
        }
    }
}
