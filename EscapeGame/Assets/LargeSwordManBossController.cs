using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class LargeSwordManBossController : MonoBehaviour
{
    public GameObject AttackCollider_1;
    public GameObject AttackCollider_2;
    public GameObject AttackCollider_3_Air;
    public bool AttackingStart = false;
    public bool AttackEnd = true;
    public bool JumpToPlayer;
    public float AttackStartRange;
    public float NextAttackWaitTime;
    private string AttackMode = null;
    private AttackColliderGetScript attack_collider_get_script;
    private SoundsController sounds_controller;
    private AudioSource audio_source;
    private Animator anim;
    public float ToPlayerDistance;
    private float TimeWaitToAttackEnd;
    private bool JumpAttackBeforeJumpNow;
    private float JumpAttackBeforeJumpTimeNow;
    private bool TimeWaitToAttackEndMode;
    private float TimeWaitToAttackEndNow;
    private GameObject Player;
    private float NextAttackWaitTimeNow;
    private Rigidbody2D rigid;
    private float DefaultGravityScale;
    private string JumpAttackMode;
    private float JumpPowerInit;
    private Tween jump_tween;
    private Tween before_jump_tween;
    private float FallAttackTimeNowFromGrounded;
    private CameraShakeScript camera_shake_script;
    private LargeSwordManBossMove large_sword_man_move;
    private float JumpProblemTimeFromGroundedNow;
    private float JumpAttackTimeNow = 0;
    private bool FallAttackOnce = false;
    private bool FallAttackGroundedOnce = false;
    public bool AirAttack;
    private bool FallGroundFromOnce;
    private bool JumpAttackBeforeJump;
    private bool JumpAttackBeforeJumpEnd;
    private bool AttackPermit = true;
    private int ToPlayerVectorX;
    public bool FallAttack;
    public GroundCheckScript ground_check_script;
    public bool JumpNow;
    public float JumpPower = 8;
    public Animator WaveAnimation;
    public Animator WindPower;
    // Start is called before the first frame update
    void Start()
    {
        attack_collider_get_script = this.gameObject.GetComponent<AttackColliderGetScript>();
        sounds_controller = this.gameObject.GetComponent<SoundsController>();
        audio_source = this.gameObject.GetComponent<AudioSource>();
        anim = this.gameObject.GetComponent<Animator>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        Player = GameObject.FindWithTag("Player");
        DefaultGravityScale = rigid.gravityScale;
        JumpPowerInit = JumpPower;
        large_sword_man_move = this.gameObject.GetComponent<LargeSwordManBossMove>();
        camera_shake_script = Camera.main.GetComponent<CameraShakeScript>();
        AttackCollider_3_Air.GetComponent<AttackColliderEvent>().Attack = 0.5f;
    }

    // Update is called once per frame
    void Update()
    {
        ToPlayerDistance = (Player.transform.position - this.transform.position).magnitude;
        if(this.transform.position.x - Player.transform.position.x > 0)
        {
            ToPlayerVectorX = 1;
        }
        else if(this.transform.position.x - Player.transform.position.x < 0)
        {
            ToPlayerVectorX = -1;
        }
        if (ground_check_script.Ground && FallAttack)
        {
            if (!FallGroundFromOnce)
            {
                StartCoroutine(camera_shake_script.Shake(0.5f, 0.3f));
                WaveAnimation.gameObject.SetActive(true);
                WaveAnimation.Play("WaveAttack");
                audio_source.PlayOneShot(sounds_controller.audios["FallAttackWave"]);
                AttackCollider_3_Air.gameObject.SetActive(false);
                FallGroundFromOnce = true;
            }
            FallAttackTimeNowFromGrounded += Time.deltaTime;

            if(FallAttackTimeNowFromGrounded > 1)
            {
                FallAttack = false;
                large_sword_man_move.enabled = true;
                AttackPermit = true;
                FallGroundFromOnce = false;
                FallAttackTimeNowFromGrounded = 0;
            }
        }
        if (JumpNow)
        {
            JumpProblemTimeFromGroundedNow += Time.deltaTime;
            if(JumpProblemTimeFromGroundedNow > 1)
            {
                if (ground_check_script.Ground)
                {
                    anim.SetBool("Fall", false);

                    JumpNow = false;
                }
                JumpProblemTimeFromGroundedNow = 0;
            }

        }
        else
        {
            JumpProblemTimeFromGroundedNow = 0;
        }
        if (ground_check_script.Ground)
        {
            AirAttack = false;
            JumpPower = JumpPowerInit;
            JumpAttackTimeNow += Time.deltaTime;
            anim.ResetTrigger("FallAttack");

            if (!JumpAttackBeforeJumpNow)
            {
                JumpAttackBeforeJumpTimeNow += Time.deltaTime;
                if(JumpAttackBeforeJumpTimeNow > 10)
                {
                    int r = Random.Range(0, 3);
                    if(r == 1)
                    {
                        if (!JumpAttackBeforeJump)
                        {
                            JumpToPlayer = true;
                        }
                    }
                    else
                    {
                        if (!JumpToPlayer)
                        {
                            JumpAttackBeforeJump = true;
                        }

                    }
                    JumpAttackBeforeJumpTimeNow = 0;
                }
                JumpAttackTimeNow = 0;
            }

            JumpAttackMode = "";
        }
        if (JumpAttackBeforeJumpEnd)
        {
            JumpToPlayer = true;
            JumpAttackBeforeJumpNow = false;
            JumpAttackBeforeJumpEnd = false;
        }
        if (ToPlayerDistance <= AttackStartRange && !AttackingStart && AttackEnd)
        {
            NextAttackWaitTimeNow += Time.deltaTime;
            if (NextAttackWaitTimeNow > NextAttackWaitTime)
            {
                AttackingStart = true;
                NextAttackWaitTimeNow = 0;
            }
        }else if(ToPlayerDistance > AttackStartRange)
        {
            AttackAnimationEnd();
        }

        if (AttackingStart && AttackEnd && AttackPermit)
        {
            AttackMode = $"Attack_{Random.Range(1, 3)}";
            anim.SetTrigger(AttackMode);
            AttackingStart = false;
        }
        else if(!AttackPermit)
        {
            AttackCollider_1.SetActive(false);
            AttackEnd = true;
            AttackCollider_2.SetActive(false);
        }
        if (TimeWaitToAttackEndMode && !AttackEnd)
        {
            TimeWaitToAttackEndNow += Time.deltaTime;
            if (TimeWaitToAttackEnd < TimeWaitToAttackEndNow)
            {
                TimeWaitToAttackEndMode = false;
                AttackAnimationEnd();
            }
        }
        if (JumpToPlayer && ground_check_script.Ground)
        {
            Vector2 PlayerToMinePositionNoma = (this.transform.position - Player.transform.position).normalized;
            //JumpAttackに関するプログラム
            anim.SetBool("Fall", false);
            Sequence sequence = DOTween.Sequence().OnStart(() =>
            {
                jump_tween = rigid.DOJump(Player.transform.position, JumpPower * Mathf.Abs(PlayerToMinePositionNoma.x), 0, 1).SetLink(this.gameObject).SetEase(Ease.Linear).OnComplete(() => {
                    rigid.gravityScale = DefaultGravityScale;
                });
            }).InsertCallback(0.3f, () => 
                anim.SetTrigger("Jump"));
            sequence.Play();
            JumpNow = true;
            anim.SetBool("Fall", true);
            rigid.gravityScale = 0;
            JumpToPlayer = false;
        }
        if (JumpAttackBeforeJump && ground_check_script.Ground)
        {
            Vector2 PlayerToMinePositionNoma = (this.transform.position - Player.transform.position).normalized;
            //JumpAttackに関するプログラム
            JumpAttackBeforeJumpNow = true;
            FallAttack = false;
            Sequence sequence = DOTween.Sequence().OnStart(() =>
            {
                before_jump_tween = rigid.DOJump(new Vector2(this.transform.position.x - this.transform.localScale.x * 5, Player.transform.position.y), JumpPower * Mathf.Abs(PlayerToMinePositionNoma.x), 0, 1).SetLink(this.gameObject).SetEase(Ease.Linear).OnComplete(() => {
                    rigid.gravityScale = DefaultGravityScale;
                    JumpAttackBeforeJumpNow = false;
                    anim.SetBool("Fall", false);
                    JumpAttackBeforeJumpEnd = true;
                });
            }).InsertCallback(0.3f, () =>
                anim.SetTrigger("Jump"));
            sequence.Play();
            JumpNow = true;
            anim.SetBool("FallAttackNow", false);
            anim.SetBool("Fall", true);
            rigid.gravityScale = 0;
            JumpAttackBeforeJump = false;
        }
        if (JumpNow)
        {
            if (!JumpAttackBeforeJumpNow)
            {
                if (Mathf.Abs(this.transform.position.x - Player.transform.position.x) < 2f && Mathf.Abs(this.transform.position.y - Player.transform.position.y) > 1.5f)
                {
                    if (JumpAttackMode == "")
                    {
                        FallAttack = true;
                    }

                }
            }

        }

        if (FallAttack)
        {
            anim.SetTrigger("FallAttack");
            JumpAttackMode = "FallAttack";
            large_sword_man_move.enabled = false;
            if (!FallAttackOnce)
            {
                audio_source.PlayOneShot(sounds_controller.audios["FallAttack"]);
                FallAttackOnce = true;
            }
            AttackCollider_3_Air.gameObject.SetActive(true);
            AttackPermit = false;
            jump_tween.Kill();
            before_jump_tween.Kill();
            rigid.velocity = new Vector2(0, -10);
        }
        else
        {
            AttackPermit = true;
            FallAttackOnce = false;
        }
        if (AirAttack)
        {
            JumpAttackMode = "AirAttack";
            JumpPower = 3;
            anim.SetTrigger("AirAttack");

        }
        anim.SetBool("FallAttackNow", FallAttack);
        anim.SetBool("Grounded", ground_check_script.Ground);
    }
    public void AttackStart()
    {
        AttackEnd = false;
        TimeWaitToAttackEnd = AnimatorPlus.GetAnimationClipLength(anim, AttackMode);
        TimeWaitToAttackEndMode = true;
    }
    public void AttackSetActive()
    {
        if (AttackMode == "Attack_1")
        {
            AttackCollider_1.gameObject.SetActive(true);
        }
        else if (AttackMode == "Attack_2")
        {
            AttackCollider_2.gameObject.SetActive(true);
        }
        else if (AttackMode == "Attack_Air")
        {
            AttackCollider_3_Air.gameObject.SetActive(true);
        }
    }
    public void AttackMiddle()
    {
        if (attack_collider_get_script.AttackColliderMode)
        {
            audio_source.PlayOneShot(sounds_controller.audios["AttackHit"]);
        }
        else
        {
            audio_source.PlayOneShot(sounds_controller.audios["AttackNone"]);
        }
    }
    public void AttackAnimationEnd()
    {
        AttackEnd = true;
        AttackCollider_1.SetActive(false);
        AttackCollider_2.SetActive(false);
        AttackCollider_3_Air.SetActive(false);
    }
    public void ResetControl()
    {
        JumpNow = false;
        JumpToPlayer = false;
        FallAttack = false;
        AttackPermit = true;
        AirAttack = false;
        JumpAttackMode = "";
        jump_tween.Kill();
        rigid.gravityScale = DefaultGravityScale;
        FallAttackTimeNowFromGrounded = 0;
    }
}
