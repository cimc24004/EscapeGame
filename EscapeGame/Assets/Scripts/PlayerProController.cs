using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.InputSystem;
public class PlayerProController : MonoBehaviour
{
    [SerializeField]
    public List<string> AttackNamesOrder = new List<string>();
    public List<string> AttackNamesOrderOnFly = new List<string>();
    public AttackColliderCheck attack_collider_check;
    private bool Attack1 = false;
    private bool Attack2 = false;
    private bool Attack3 = false;
    private bool AttackUp1 = false;
    private bool AttackUp2 = false;
    private bool Attack3End = false;
    private int AttackNowCount;
    private int AttackNowOnFlyCount;
    private float TimeFromAttackLeftNow;
    private bool TimeFromAttack;
    public bool AttackEnd = true;

    private Animator anim;
    public float AttackStartCanTime;

    public GameObject PlayerTeleporrtingObject;
    private GameObject GameController;

    private GameControllerScript game_controller_script;
    private SteminaValueSet stemina_value_set;

    private SoundChnageAttack SoundChangeAttack;


    [Header("攻撃コライダー一覧")]


    public float ShakingCameraPowerByAttacking;

    private PlayerStatus player_status;
    public bool AttackPermit = true;
    public bool PermitAll = true;
    private bool once = false;
    private bool once_audio_play_bigAttack;
    private Animator AttackDownObjectAnim;
    public Color32 Myinitcolor;
    public Color32 SpecialAttackMyColor;
    private AttackToTarget attack_to_target;
    private PlayerProMove player_move_script;
    

    [Header("時間を指定")]

    private Rigidbody2D rigid;

    private GroundCheckScript ground_check_script;



    private AnimatorSpeedChange animator_spped_change_script;

    private CameraShakeScript camera_shake_script;

    private AnimationNameManagerPlayerPro animation_name_manager_player;
    
    private CharactorMovePermit charactor_move_permit;

    private ChaseCameraToPlayer chase_camera_to_player;
    private DoClimbScript do_climb_player;

    private bool AwakingNow;



    private float DefaultGravityScale;
    


    public float NextSlideTimePermit = 1;



    public GameObject Ground;


    float AttackPermitMoveNow;


    private bool AttackMovePermit;



    [HideInInspector]
    public float NowSlidePermitTime = 0;

    private GameObject Maincamera;
    private CameraExpansion camera_expansion;
    private bool once_attack;
    private Tweener tweener;
    private PlayerInput player_input;
    private InputAction attack_action;
    public GameObject AttackSoundObject;
    private PlayerSkillManager player_skill_manager;
    private PlayerSkillController player_skill_controller;
    // Start is called before the first frame update

    void Start()
    {
        anim = GetComponent<Animator>();
        Maincamera = Camera.main.gameObject;
        camera_expansion = Maincamera.GetComponent<CameraExpansion>();
        player_status = this.gameObject.GetComponent<PlayerStatus>();
        chase_camera_to_player = Maincamera.GetComponent<ChaseCameraToPlayer>();
        player_skill_manager = this.gameObject.GetComponent<PlayerSkillManager>();
        charactor_move_permit = this.gameObject.GetComponent<CharactorMovePermit>();
        animation_name_manager_player = this.gameObject.GetComponent<AnimationNameManagerPlayerPro>();
        stemina_value_set = this.gameObject.GetComponent<SteminaValueSet>();
        Debug.Log("PlayerTags: " + GameObject.FindGameObjectsWithTag("Player").Length);
        do_climb_player = this.gameObject.GetComponent<DoClimbScript>();
        player_skill_controller = this.gameObject.GetComponent<PlayerSkillController>();
        NowSlidePermitTime = NextSlideTimePermit;
        GameController = GameObject.FindWithTag("GameController");
        attack_to_target = this.gameObject.GetComponent<AttackToTarget>();
        game_controller_script = GameController.GetComponent<GameControllerScript>();
        



        Myinitcolor = this.gameObject.GetComponent<SpriteRenderer>().color;
        player_move_script = this.gameObject.GetComponent<PlayerProMove>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();


        
        camera_shake_script = Camera.main.GetComponent<CameraShakeScript>();
        SoundChangeAttack = AttackSoundObject.GetComponent<SoundChnageAttack>();
        DefaultGravityScale = rigid.gravityScale;
        animator_spped_change_script = this.gameObject.GetComponent<AnimatorSpeedChange>();
        ground_check_script = Ground.GetComponent<GroundCheckScript>();
        player_input = GameController.GetComponent<PlayerInput>();
        attack_action = player_input.currentActionMap["Attack"];
    }

    // Update is called once per frame
    void Update()
    {


        if (player_move_script.RollMode)
        {
            ResetAttacks();
            return;
        }

        rigid.WakeUp();
        if (player_status.Death)
        {
            AttackPermit = false;
            ResetAttacks();
            if(animation_name_manager_player.move_animation_mode == AnimationNameManagerPlayerPro.MoveAnimationMode.Int){
                anim.SetInteger(animation_name_manager_player.MoveAnimationKeyName, 0);
            }else{
                anim.SetBool(animation_name_manager_player.MoveAnimationKeyName, false);
            }
            anim.SetBool(animation_name_manager_player.JumpAnimationName, false);
            return;
        }
        if (!PermitAll)
        {
            
            if(animation_name_manager_player.move_animation_mode == AnimationNameManagerPlayerPro.MoveAnimationMode.Int){
                anim.SetInteger(animation_name_manager_player.MoveAnimationKeyName, 0);
            }else{
                anim.SetBool(animation_name_manager_player.MoveAnimationKeyName, false);
            }


            return;
        }



        if(TimeFromAttack){
            TimeFromAttackLeftNow += Time.deltaTime;
            rigid.velocity = Vector2.zero;
            if(0.5f < TimeFromAttackLeftNow){
                TimeFromAttack = false;
                player_move_script.PermitXMove = true;
                rigid.gravityScale = DefaultGravityScale;
                TimeFromAttackLeftNow = 0;
            }
        }


        if (AttackEnd && !player_skill_controller.AttackDownNow)
        {
            if (attack_action.WasPressedThisFrame())
            {
                if(player_status.SteminaCheck(stemina_value_set.stemina_value["NormalAttack"])){
                    AttackKeyEvent();
                }
            }
            else if(attack_action.WasReleasedThisFrame())
            {
                if(player_status.SteminaCheck(stemina_value_set.stemina_value["NormalAttack"])){
                    AttackUpEvent();
                }
            }
        }

        if(player_status.Death){
            if(Time.timeScale == 0.5f){
                Time.timeScale = 1;
            }
        }



        if(AttackMovePermit){
            AttackPermitMoveNow += Time.deltaTime;
            if(AttackPermitMoveNow > 0.1f){
                player_move_script.PermitMove = true;
                AttackMovePermit = false;
                AttackPermitMoveNow = 0;
            }
        }else{
            AttackPermitMoveNow = 0;
        }
    }

    private void FixedUpdate() {
        if(do_climb_player.HoldWallNow){
            player_status.SteminaRangeSet(stemina_value_set.stemina_value["HoldClimb"]);
            if(!player_status.SteminaCheck(stemina_value_set.stemina_value["HoldClimb"])){
                //壁をつかんでてスタミナがなかったら。　手を放す
                do_climb_player.ClimbLeaveMode = true;
                
            }else{
            }
        }

    }


    public void ResetAttacks()
    {
        Attack1 = false;
        Attack2 = false;
        Attack3 = false;
        AttackEnd = true;
        player_move_script.PermitMove = true;
        AttackNowCount = 0;
        AttackNowOnFlyCount = 0;
    }
    public void AttacksPlayStart()
    {
        AttackEnd = false;

    }
    public void PlayerStatusUp()
    {
        player_status.Attack = player_status.AttackUp;
    }
    public void PlayerStatusReset()
    {
        player_status.Attack = player_status.InitAttack;

    }



    public void AttacksMiddle()
    {
            if (!attack_collider_check.Collider)
            {
                SoundChangeAttack.AudioPlay(AttackMode.AttackNone);
            }
            else
            {
                GameObject target_one = attack_to_target.attack_collider_check.Targets[0];
                Debug.Log(target_one);
                if (target_one.tag == "Enemy")
                {
                    if (!target_one.GetComponent<EnemyStatus>().Death)
                    {
                        SoundChangeAttack.AudioPlay(AttackMode.AttackHit);
                    }
                    else
                    {
                        SoundChangeAttack.AudioPlay(AttackMode.AttackNone);
                    }
                }
                else if (target_one.tag == "Boss")
                {
                    if (!target_one.GetComponent<BossStatus>().Death)
                    {
                        SoundChangeAttack.AudioPlay(AttackMode.AttackHit);
                    }
                    else
                    {
                        SoundChangeAttack.AudioPlay(AttackMode.AttackNone);
                    }
                }


            }
            attack_to_target.Attack(AttackToTarget.Target.Enemy, player_status.Attack);
    }
    public void AttacksEnd()
    {
        AttackEnd = true;
        AttackMovePermit = true;


        AttackNowCount += 1;
        if(AttackNowCount >= AttackNamesOrder.Count){
            AttackNowCount = 0;
        }

        AttackNowOnFlyCount += 1;
        if(AttackNowOnFlyCount >= AttackNamesOrderOnFly.Count){
            AttackNowOnFlyCount = 0;
        }
    }


    public void Attack1PlayStart()
    {
        Attack1 = true;
        Attack3End = false;
    }
    public void Attack2PlayStart()
    {


        Attack2 = true;

    }
    public void Attack3PlayStart()
    {
        Attack3 = true;
    }


    public void AttackKeyEvent()
    {
        if(!AttackPermit){
            return;
        }

        if(!once_attack){

            once_attack = true;
        }
        
        player_move_script.enabled = false;
        anim.SetBool(animation_name_manager_player.MoveAnimationKeyName, false);
        if(ground_check_script.Ground){
            rigid.velocity = new Vector2(0, rigid.velocity.y);
        }else{
            rigid.velocity = new Vector2(0, 0);
        }

    }
    public void AttackUpEvent()
    {
        once_attack = false;
        tweener.Kill();
        rigid.gravityScale = 0;
        player_move_script.PermitXMove = false;
        player_move_script.enabled = true;

        chase_camera_to_player.PermitMove = true;
        TimeFromAttack = true;
        if(ground_check_script.Ground){
            if(AttackEnd && AttackPermit){
                //普通の攻撃をするだけ。
                anim.SetTrigger(AttackNamesOrder[AttackNowCount]);
                player_status.SteminaRangeSet(stemina_value_set.stemina_value["NormalAttack"]);
            }
        }else if(!ground_check_script.Ground){
            //空中にいたら
            if(AttackEnd && AttackPermit){
                //普通の攻撃をするだけ。
                anim.SetTrigger(AttackNamesOrderOnFly[AttackNowOnFlyCount]);
                player_status.SteminaRangeSet(stemina_value_set.stemina_value["NormalAttack"]);
            }
        }
    }

    public void AttackShakingCamera(float magnitude){
        if(magnitude == 0){
            StartCoroutine(camera_shake_script.Shake(0.1f, ShakingCameraPowerByAttacking));
        }else{
            StartCoroutine(camera_shake_script.Shake(0.1f, magnitude));
        }
    }

}
