using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Events;
using UnityEngine.InputSystem;
public class DoClimbScript : MonoBehaviour
{
    public HeadCheckScript HeadCheckScript;
    private Animator anim;
    private Rigidbody2D rigid;
    private float DefaultGravityScale;
    private AnimationNameManagerPlayerPro animation_name_manager;
    private PlayerProMove player_pro_move;
    private PlayerProController player_pro_controller;
    private GameObject GameController;
    private PlayerInput player_input;
    private float ClimbUpAnimForTime = 0f;
    private float ClimbUpAnimForTimeNow = 0;
    private float WallPermitToTrueWaitTime = 1;
    private float WallPermitTOTrueWaitTimeNow = 0;
    private bool ClimbUpOnce = false;
    private bool ClimbUpStart = false;
    private bool ClimbUpStartTimeMeasureMode = false;
    private int DirectionX;
    private bool PermitMomentAfterOnce = false;
    private Collider2D collider;
    public bool IsHitOnWall;
    public bool WallLeaveKeyPush;
    public bool WallOn;
    public bool WallOnPermit = true;
    public bool WallOnPermitMoment = true;
    public bool WallOnStart;
    public bool ClimbUpMode;
    public bool HoldWallNow;
    public bool ClimbLeaveMode;
    public KeyCode ClimbUpKey;
    public KeyCode ClimbDownKey;

    public GameObject WallClimbObject;
    public GameObject MovePositionObject;
    public UnityEvent ClimbHittingEvent;
    public UnityEvent ClimbAwakingEvent;

    // Start is called before the first frame update
    void Start()
    {
        anim = this.gameObject.GetComponent<Animator>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        player_pro_move = this.gameObject.GetComponent<PlayerProMove>();
        animation_name_manager = this.gameObject.GetComponent<AnimationNameManagerPlayerPro>();
        DefaultGravityScale = rigid.gravityScale;
        player_pro_controller = this.gameObject.GetComponent<PlayerProController>();
        collider = this.gameObject.GetComponent<Collider2D>();
        GameController = GameObject.FindWithTag("GameController");
        player_input = GameController.GetComponent<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    {
        IsHitOnWall = HeadCheckScript.HeadHit;
        if(!WallOnStart && IsHitOnWall){
            //�G�ꂽ�Ƃ��̍ŏ��̏���
            Debug.Log("collider_bounds_center_x: " + collider.bounds.center.x);
            WallOn = true;
            WallOnStart = true;
        }

        if (!IsHitOnWall)
        {
            //離れたとき
            WallOnPermitMoment = true;
            if(ClimbLeaveMode){
                ClimbLeaveMode = false;
                WallOnPermit = true;
            }
        }else{
            //触れてるとき
        }
        if(ClimbLeaveMode){
            //壁つかみアクションから解放したいとき
            // rigid.velocity = Vector2.down;
            player_pro_controller.PermitAll = true;
            player_pro_controller.AttackEnd = true;
            Debug.Log("ClimbLeaveMode-----");
            player_pro_move.enabled = true;
            rigid.isKinematic = false;
            HoldWallNow = false;
            WallOn = false;
            if(!PermitMomentAfterOnce){
                anim.SetTrigger("HoldLeave");
                anim.SetBool("ClimbHoldMode", false);
                PermitMomentAfterOnce = true;
            }
            WallOnPermit = false;
        }

        if (WallOn && WallOnPermit && WallOnPermitMoment)
        {
            this.transform.position = new Vector2(HeadCheckScript.ChildMoveObject.transform.position.x, HeadCheckScript.ChildMoveObject.transform.position.y);
            PermitMomentAfterOnce = false;
            rigid.velocity = Vector2.zero;
            rigid.isKinematic = true;
            player_pro_move.enabled = false;
            player_pro_controller.PermitAll = false;
            HoldWallNow = true;
            anim.SetBool("ClimbHoldMode", true);
            if (player_pro_move.jump_action.triggered)
            {
                ClimbUpMode = true;
                WallOnPermitMoment = false;

                WallOn = false;
            }
            if(player_pro_move.slide_action.triggered)
            {
                ClimbLeaveMode = true;
            }
        }
        else
        {
            if (ClimbUpMode)
            {
                Debug.Log("ClimbUpMode----------------------");
                HoldWallNow = false;
                if (!ClimbUpOnce)
                {
                    anim.SetTrigger("ClimbUp");
                    ClimbUpAnimForTime = AnimatorPlus.GetAnimationClipLength(anim, "ClimbUp");
                    ClimbUpOnce = true;
                }
                if (ClimbUpStartTimeMeasureMode)
                {
                    ClimbUpAnimForTimeNow += Time.deltaTime;
                }
                if (ClimbUpAnimForTime < ClimbUpAnimForTimeNow)
                {
                    PositionMove();
                    ClimbUpMode = false;
                    ClimbUpOnce = false;
                    rigid.isKinematic = false;
                    anim.SetBool("ClimbHoldMode", false);
                    Debug.Log("ClimbUpTimeForAnim-----");
                    player_pro_move.enabled = true;
                    player_pro_controller.PermitAll = true;
                    ClimbUpStartTimeMeasureMode = false;
                    ClimbUpStart = false;
                }
               
                WallOn = false;

            }
            else
            {
                WallOnStart = false;
                ClimbUpAnimForTimeNow = 0;
            }


        }



        anim.SetBool(animation_name_manager.ClimbName, WallOn);
    }

    public void DOClimbHitting(){
        ClimbHittingEvent.Invoke();
    }
    public void DOClimbAwaking(){
        ClimbAwakingEvent.Invoke();
    }
    private void PositionMove(){
        this.transform.position = WallClimbObject.transform.position;
    }
    public void ClimbUpOnStart()
    {
        ClimbUpStartTimeMeasureMode = true;
    }
}
