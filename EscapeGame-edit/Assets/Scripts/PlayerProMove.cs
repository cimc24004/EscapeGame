using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerProMove : MonoBehaviour
{
    public float speed = 8;
    public PhysicsMaterial2D jump_change_physicMaterial;
    private GameObject GameController;
    private float SpeedInit = 0;
    public float speedUp = 10;
    public float JumpFlap = 20;
    private PlayerInput player_input;
    public float RollSpeed = 10;

    public bool PermitMove;

    public bool RollMode;

    public KeyCode MoveSpeedUpKey;
    public KeyCode JumpKey;
    public KeyCode SlowWalk;
    private Rigidbody2D rigid;
    private bool JumpMode;
    private PlayerProController player_pro_controller;

    public float RollWhileTime = 1;
    public float RollWaitTime = 1;
    private float RollTimeNow;
    private float RollWaitTimeNow;
    public bool RollPermitMoment = true;
    public bool RollPermitForever = true;
    public bool PermitXMove = true;
    public bool RunMode = false;
    public float RollGravityScale;
    public AnimationCurve RollAnimationVelocity;

    Animator anim;
    [HideInInspector]
    public float x;
    [HideInInspector]
    public float y;

    public GroundCheckScript ground_check_script;
    public GameObject JumpEffectPrefab; 
    public GameObject JumpEffectCreatePosition;

    public bool JumpOnce;
    private bool JumpTwice;
    private float DefaultGravityScale;
    private bool JumpNow;

    public bool JumpPermitForever = true;
    public bool JumpPermitMoment = true;
    [HideInInspector]
    public int DirectionX;
    [HideInInspector]
    public float DefaultRotationZ;
    private bool JumpOnceEffect;

    private Vector2 DefaultLocalScale;
    private AnimationNameManagerPlayerPro anim_name_pro;
    private SteminaValueSet stemina_value_set;
    private PlayerSlopeManager player_slope_manager;
    private PlayerStatus player_status;

    private bool FlyNow = false;
    private float LayerChangeFromRollEndTimeNow;
    private bool GroundOnce = false;
    private bool LayerChangeFromRollEndMode;
    private bool JumpPushKey;

    private bool IsGrounded;
    private bool RollModeOnce;
    private bool JumpRun;
    private bool SlowWalkMode;
    private InputAction move_action;
    [HideInInspector]
    public InputAction jump_action;
    [HideInInspector]
    public InputAction slide_action;
    private InputAction run_switch_action;

    void Start(){
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        anim = this.gameObject.GetComponent<Animator>();
        anim_name_pro = this.gameObject.GetComponent<AnimationNameManagerPlayerPro>();
        DefaultLocalScale = this.transform.localScale;
        SpeedInit = speed;
        player_pro_controller = this.gameObject.GetComponent<PlayerProController>();
        player_status = this.gameObject.GetComponent<PlayerStatus>();
        stemina_value_set = this.gameObject.GetComponent<SteminaValueSet>();
        player_slope_manager = this.gameObject.GetComponent<PlayerSlopeManager>();
        DefaultRotationZ = this.transform.rotation.z;
        DefaultGravityScale = rigid.gravityScale;
        GameController = GameObject.FindWithTag("GameController");
        player_input = GameController.GetComponent<PlayerInput>();
        move_action = player_input.currentActionMap["Move"];
        jump_action = player_input.currentActionMap["Jump"];
        slide_action = player_input.currentActionMap["Slide"];
        run_switch_action = player_input.currentActionMap["RunSwitch"];
    }

    void Update(){
        x = move_action.ReadValue<Vector2>().x;
        y = move_action.ReadValue<Vector2>().y;
        IsGrounded = ground_check_script.Ground;
        anim.SetBool("Grounded", IsGrounded);
        JumpPushKey = jump_action.triggered;
        
        if (PermitMove && PermitXMove){
            if(x > 0){
                this.transform.localScale = new Vector2(1 * DefaultLocalScale.x, this.transform.localScale.y);  
            }else if(x < 0){
                this.transform.localScale = new Vector2(-1 * DefaultLocalScale.x, this.transform.localScale.y);  
            }
        }
        if(this.transform.localScale.x > 0)
        {
            DirectionX = 1;
        }
        else if(this.transform.localScale.x < 0)
        {
            DirectionX = -1;

        }
        if (x > 0 || x < 0){
            anim.SetBool(anim_name_pro.MoveAnimationKeyName, true);
        }else if(x == 0){
            anim.SetBool(anim_name_pro.MoveAnimationKeyName, false);
        }
        
        if(run_switch_action.WasPressedThisFrame())
        {
            if (RunMode)
            {
                RunMode = false;
            }
            else
            {
                RunMode = true;
            }
        }
        //else if (run_switch_action.WasReleasedThisFrame())
        //{
        //    RunMode = false;
        //}

        if (RunMode)
        {
            speed = speedUp;
        }
        else
        {
            speed = SpeedInit;
        }

        if (player_status.SteminaCheck(stemina_value_set.stemina_value["Slide"]) && PermitMove){
            if(slide_action.triggered && x != 0 && !RollMode && player_status.RollPermit && RollPermitMoment && RollPermitForever){
                //↓を押してたらかつ横移動していたら Slide回避する。
                RollEvent();
                player_status.SteminaRangeSet(stemina_value_set.stemina_value["Slide"]);
                PermitXMove = false;
                JumpPermitMoment = false;
                if(!player_pro_controller.AttackEnd){
                    player_pro_controller.ResetAttacks();
                }
            }
        }


        if(Input.GetKey(SlowWalk)){
            SlowWalkMode = true;
        }
        if(Input.GetKeyUp(SlowWalk)){
            SlowWalkMode = false;
        }
        if(x > 0 || x < 0){
            if(SlowWalkMode){
                anim.SetBool("Walk", true);
            }else{
                anim.SetBool("Run", true);
            }
        }else{
            anim.SetBool("Walk", false);
        }

        if (IsGrounded)
        {
            if(player_pro_controller.AttackEnd){
                anim.SetBool("FallDown", false);
            }
            if(JumpMode){
                anim.SetBool("JumpMode", false);
            }
            if(!GroundOnce){
                JumpOnce = false;
                JumpMode = false;
                rigid.sharedMaterial = null;
                JumpTwice = false;
                JumpOnceEffect = false;
                FlyNow = false;
                JumpRun = false;

                GroundOnce = true;

            }
            // JumpNow = false;
        }
        if (!IsGrounded)
        {
            JumpNow = false;
            GroundOnce = false;
            anim.SetBool("FallDown", true);
            FlyNow = true;
            rigid.sharedMaterial = jump_change_physicMaterial;
        }
        if(player_slope_manager.IsOnWall){
            rigid.sharedMaterial = jump_change_physicMaterial;
        }
        if(player_status.SteminaCheck(stemina_value_set.stemina_value["Jump"]) && PermitMove){
            if(JumpPushKey){
                // Debug.Log("---Update: " + JumpOnce);
                if (IsGrounded && !player_status.BlockMode && !JumpOnce && JumpPermitForever && JumpPermitMoment){
                    if(player_pro_controller.AttackEnd){
                        anim.SetTrigger(anim_name_pro.JumpAnimationName);
                    }
                    JumpMode = true;
                    player_pro_controller.StoreReset();
                    JumpRun = true;
                    JumpOnce = true;
                    JumpNow = true;
                    JumpTwice = false;
                }else if(!IsGrounded && JumpOnce && !JumpTwice && JumpPermitMoment && JumpPermitForever){
                    JumpRun = true;

                    JumpOnce = false;
                    player_pro_controller.StoreReset();
                    JumpTwice = true;
                }
            }
        }
        if(RollMode){
            rigid.gravityScale = RollGravityScale;

            this.transform.rotation = Quaternion.Euler(0, 0, player_slope_manager.slopeDownAngle * Mathf.Clamp(this.transform.localScale.x, -1, 1) * -1);
            LayerChangeFromRollEndMode = false;
            LayerChangeFromRollEndTimeNow = 0;
            RollModeOnce = false;
        }else{
            if(!LayerChangeFromRollEndMode){
                LayerChangeFromRollEndTimeNow += Time.deltaTime;
                
                if(LayerChangeFromRollEndTimeNow > 0.5f){
                    this.gameObject.layer = LayerMask.NameToLayer("Player");
                    LayerChangeFromRollEndMode = true;
                    player_status.AttackedPermit = true;
                    LayerChangeFromRollEndTimeNow = 0;
                }
            }

            if(!RollModeOnce){
                rigid.gravityScale = DefaultGravityScale;
                this.transform.rotation = Quaternion.Euler(0, 0, DefaultRotationZ);
                RollModeOnce = true;
            }
            
        }
    }
    void FixedUpdate()
    {
        if(PermitXMove && PermitMove){
            rigid.velocity = new Vector2(x * speed, rigid.velocity.y);
        }else{
            //PermitMoveやPermitXMoveがFalseならーーー
            if(!PermitMove){
                rigid.velocity = new Vector2(rigid.velocity.x, rigid.velocity.y);
            }
            if(!PermitXMove){
                rigid.velocity = new Vector2(0, rigid.velocity.y);
            }
        }
        if(PermitMove){
            
            if(JumpRun){
                player_status.SteminaRangeSet(stemina_value_set.stemina_value["Jump"]);
                if(JumpPermitMoment && JumpPermitForever){
                    if (JumpOnce && !JumpTwice && IsGrounded)
                    {
                        Debug.Log("このなぞりろんとってるーーーー？？？1111");
                        //一段目のジャンプ！！
                        rigid.velocity = (new Vector2(rigid.velocity.x, JumpFlap));
                        JumpOnceEffect = false;
                        CreateJumpEffect();
                        // if(player_pro_controller.AttackEnd){
                        //     anim.SetTrigger(anim_name_pro.JumpAnimationName);
                        // }
                    }
                    else if(!JumpOnce && JumpTwice && !IsGrounded){
                        //二段ジャンプ
                        rigid.velocity = (new Vector2(rigid.velocity.x,JumpFlap));
                        JumpOnceEffect = false;
                        CreateJumpEffect();
                        JumpTwice = false;
                    }
                }

                JumpRun = false;
            }

        }
        if(RollMode){
            //ロールモードの間ずっと再生しておく
            anim.SetBool(anim_name_pro.RollAnimationName, true);
            float RollSpeedGet = RollAnimationVelocity.Evaluate(RollTimeNow);
            rigid.velocity = new Vector2(RollSpeed * this.transform.localScale.x * RollSpeedGet, -3);
            RollTimeNow += Time.deltaTime;
            if(RollTimeNow > RollWhileTime){
                RollEnd();
                RollTimeNow = 0;
            }
        }else{
            anim.SetBool(anim_name_pro.RollAnimationName, false);
        }
        if(!RollMode && !RollPermitMoment){
            
            //ロール回避が終えた後、数秒間待って次のロール回避を許可する。
            
            RollWaitTimeNow += Time.deltaTime;
            if(RollWaitTimeNow > RollWaitTime){
                RollPermitMoment = true;
                RollWaitTimeNow = 0;
            }
        }
    }
    public void RollEvent(){
        // this.gameObject.tag = Layer
        this.gameObject.layer = LayerMask.NameToLayer("Roll");
        player_pro_controller.StoreReset();
        player_pro_controller.StorePermit = false;
        player_pro_controller.BlockPermit = false;

        player_status.NextAttackedNone = false;
        player_status.BlockDefenseHere = false;
        player_pro_controller.ResetAttacks();

        anim.SetBool(anim_name_pro.StoreName, false);
        RollMode = true;
        RollPermitMoment = false;
        player_status.AttackedPermit = false;
        StartCoroutine(Coroutine.WaitByTime(RollWhileTime, () => {
            RollEnd();
        }));
    }

    public void RollEnd(){
        RollMode = false;
        PermitXMove = true;
        JumpPermitMoment = true;
        rigid.velocity = new Vector2(0, rigid.velocity.y);
        anim.SetBool(anim_name_pro.RollAnimationName, false);
        player_pro_controller.ResetAttacks();
        player_pro_controller.BlockPermit = true;
        player_pro_controller.StoreReset();
    }

    void CreateJumpEffect(){
        if(!JumpOnceEffect){
            Instantiate(JumpEffectPrefab, JumpEffectCreatePosition.transform.position, Quaternion.identity);
            JumpOnceEffect = true;
        }

    }
    public void MoveDeathEvent(){
        JumpRun = false;
        RollMode = false;
        anim.SetBool(anim_name_pro.MoveAnimationKeyName, false);
        PermitMove = false;
    }
}
