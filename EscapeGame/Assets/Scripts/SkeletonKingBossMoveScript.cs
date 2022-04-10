using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonKingBossMoveScript : MonoBehaviour
{
    public GroundCheckScript ground_check_script;
    public float MoveSpeed;
    public bool MoveMode;

    public float StopRange;
    Animator anim;
    Rigidbody2D rigid;

    public bool MoveNow;

    public bool MovePermit = true;

    Vector3 DefaultLocalScale;

    int PlusOrMinusToPlayerDistance;

    public float MeToPlayerDistance;

    GameObject Player;

    SkeletonKingBossControllerScript skeleton_boss_controller;

    public bool DirectionChangePermit = true;

    // Start is called before the first frame update
    void Start()
    {
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        anim = this.gameObject.GetComponent<Animator>();
        DefaultLocalScale = this.transform.localScale;
        Player = GameObject.FindWithTag("Player");
        skeleton_boss_controller = this.gameObject.GetComponent<SkeletonKingBossControllerScript>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        MeToPlayerDistance = this.transform.position.x - Player.transform.position.x;
        
        if(MeToPlayerDistance > 0){
            PlusOrMinusToPlayerDistance = -1;
        }else{
            PlusOrMinusToPlayerDistance = 1;
        }
        if(DirectionChangePermit){
            this.transform.localScale = new Vector3(PlusOrMinusToPlayerDistance * DefaultLocalScale.x, DefaultLocalScale.y, DefaultLocalScale.z);
        }
        if(StopRange > Mathf.Abs(MeToPlayerDistance)){
            MoveMode = false;
        }else{
            MoveMode = true;
        }
        if(MovePermit){
            if(MoveMode){
                rigid.velocity = new Vector2(PlusOrMinusToPlayerDistance * MoveSpeed, rigid.velocity.y);
                MoveNow = true;
            }else{
                // rigid.velocity = Vector2.zero;
                MoveNow = false;
            }
        }

        anim.SetBool("Walk", MoveNow);
        anim.SetBool("Grounded", ground_check_script.Ground);
    }
}
