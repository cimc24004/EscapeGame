using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Sirenix.OdinInspector;

public class PlayerSkillController : SerializedMonoBehaviour
{
    //プレイヤースキルの動きをやる
    private PlayerProController player_controller;
    private PlayerProMove player_pro_move;
    private PlayerInput player_input;
    private GameObject game_controller;
    private Animator anim;
    private CharactorMovePermit player_move_permit;
    private PlayerSkillManager player_skill_manager;
    private GroundCheckScript ground_check_script;
    private InputAction attack_action;
    private DoClimbScript do_climb_player;
    private Rigidbody2D rigid;


    private float AttackDownEndAfterWaitTimeNow;
    private bool AttackDownEndAfterOnceMode = false;
    private bool attack_down_animation_end_once = false;
    private SoundsController AttackDownSoundsController;
    private bool AttackDownStartOnce = false;
    private bool AttackDownOnce = false;
    private float attack_down_object_anim_time;
    private float AttackDownObjectColOnTimeNow = 0;
    private CameraShakeScript camera_shake_script;
    private bool attack_end_once = false;
    private float AdmitMovementPlayerFromAttackDownEndTimeNow;
    private bool OnceAttackMagicAreaEffect;
    private EffectManager effect_manager;

    [Header("落下攻撃設定")]
    [HideInInspector]
    public bool AttackDownNow;
    public AudioSource AttackDownAudioSource;
    public float AttackDownEndWhileTime;
    public float AttackDownSpeed = 3f;
    public GameObject AttackDownWave;
    private void Start()
    {
        player_controller = this.gameObject.GetComponent<PlayerProController>();
        player_pro_move = this.gameObject.GetComponent<PlayerProMove>();
        game_controller = GameObject.FindWithTag("GameController");
        player_input = game_controller.GetComponent<PlayerInput>();
        anim = this.gameObject.GetComponent<Animator>();
        do_climb_player = this.gameObject.GetComponent<DoClimbScript>();
        player_skill_manager = this.gameObject.GetComponent<PlayerSkillManager>();
        player_move_permit = this.gameObject.GetComponent<CharactorMovePermit>();
        ground_check_script = player_controller.Ground.GetComponent<GroundCheckScript>();
        attack_action = player_input.currentActionMap["Attack"];
        AttackDownSoundsController = this.gameObject.GetComponent<SoundsController>();
        camera_shake_script = Camera.main.GetComponent<CameraShakeScript>();
        effect_manager = this.gameObject.GetComponent<EffectManager>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
    }

    private void Update()
    {


        if (player_controller.AttackEnd)
        {
            if (!ground_check_script.Ground)
            {
                if (player_pro_move.y < 0 && attack_action.WasPressedThisFrame() && !AttackDownNow)
                {
                    //if (player_skill_manager.SkillCheck("落下攻撃"))
                    //{
                        //地面に接していない　かつ 落下攻撃キーをおしたら
                        if (!AttackDownStartOnce)
                        {
                            anim.SetBool("AttackDownEnd", false);
                            player_pro_move.PermitXMove = false;
                            player_pro_move.PermitMove = false;
                            do_climb_player.HeadCheckScript.gameObject.SetActive(false);
                            anim.SetTrigger("AttackDownStart");
                            rigid.velocity = new Vector2(0, -AttackDownSpeed);
                            AttackDownStartOnce = true;
                            AttackDownAudioSource.PlayOneShot(AttackDownSoundsController.audios["AttackDown"]);
                            player_controller.AttackPermit = false;
                        }
                        AttackDownOnce = false;
                        AttackDownNow = true;
                        anim.SetBool("AttackDown", true);
                    //}

                }
            }
        }


        if (AttackDownNow)
        {
            AttackDownObjectColOnTimeNow += Time.deltaTime;
            if (attack_down_object_anim_time < AttackDownObjectColOnTimeNow)
            {
                //アニメーション終了時
                //AttackDownColliderObject.SetActive(false);
            }
            AttackDownEndAfterOnceMode = false;
        }
        else
        {
            AttackDownEndAfterWaitTimeNow += Time.deltaTime;
            if (AttackDownEndAfterWaitTimeNow > AnimatorPlus.GetAnimationClipLength(anim, "AttackDownEnd"))
            {
                if (!AttackDownEndAfterOnceMode)
                {
                    attack_down_animation_end_once = false;
                    player_pro_move.PermitMove = true;
                    player_pro_move.PermitXMove = true;
                    player_controller.AttackPermit = true;
                    AttackDownEndAfterOnceMode = true;
                }

            }
        }
        if (ground_check_script.Ground && AttackDownNow)
        {
            //落下攻撃中でかつ地面に接したら 
            anim.SetBool("AttackDown", false);
            if (!AttackDownOnce)
            {
                StartCoroutine(camera_shake_script.Shake(0.3f, 2));
                AttackDownWave.SetActive(true);
                do_climb_player.HeadCheckScript.gameObject.SetActive(true);
                AttackDownOnce = true;
            }
            rigid.velocity = Vector2.zero;
            AdmitMovementPlayerFromAttackDownEndTimeNow += Time.deltaTime;
            if (AdmitMovementPlayerFromAttackDownEndTimeNow >= AttackDownEndWhileTime)
            {
                //落下攻撃して着地して数秒間経ったら落下攻撃やめるアニメーション再生。
                anim.SetBool("AttackDownEnd", true);
                AdmitMovementPlayerFromAttackDownEndTimeNow = 0;
                AttackDownObjectColOnTimeNow = 0;

                OnceAttackMagicAreaEffect = false;
                AttackDownNow = false;
                // ResetAttacks();

            }
            else
            {
                player_pro_move.PermitMove = false;
                AttackDownEndAfterWaitTimeNow = 0;
                if (!OnceAttackMagicAreaEffect)
                {
                    effect_manager.EffectCreateWithPrefab(EffectManager.EffectMode.Dush);
                    OnceAttackMagicAreaEffect = true;
                }
            }
            AttackDownStartOnce = false;
        }
    }


}
