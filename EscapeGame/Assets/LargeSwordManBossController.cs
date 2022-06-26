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
    private bool TimeWaitToAttackEndMode;
    private float TimeWaitToAttackEndNow;
    private GameObject Player;
    private float NextAttackWaitTimeNow;
    private Rigidbody2D rigid;
    private float DefaultGravityScale;
    private string JumpAttackMode;
    private float JumpPowerInit;
    private Tween jump_tween;
    public bool AirAttack;
    public bool FallAttack;
    public GroundCheckScript ground_check_script;
    public bool JumpNow;
    public float JumpPower = 8;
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
    }

    // Update is called once per frame
    void Update()
    {
        ToPlayerDistance = (Player.transform.position - this.transform.position).magnitude;
        if (ground_check_script.Ground)
        {
            JumpNow = false;
            anim.SetBool("Fall", false);
            AirAttack = false;
            FallAttack = false;
            JumpPower = JumpPowerInit;
            JumpAttackMode = "";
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

        if (AttackingStart && AttackEnd)
        {
            AttackMode = $"Attack_{Random.Range(1, 3)}";
            anim.SetTrigger(AttackMode);
            AttackingStart = false;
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
            //JumpAttack‚ÉŠÖ‚·‚éƒvƒƒOƒ‰ƒ€
            jump_tween = rigid.DOJump(Player.transform.position, JumpPower * Mathf.Abs(PlayerToMinePositionNoma.x), 0, 1).SetLink(this.gameObject).SetEase(Ease.Linear).OnComplete(() => {
                rigid.gravityScale = DefaultGravityScale;
            });
            JumpNow = true;
            anim.SetTrigger("Jump");
            anim.SetBool("Fall", true);
            rigid.gravityScale = 0;
            JumpToPlayer = false;
        }

        if (JumpNow)
        {
            if (Mathf.Abs(this.transform.position.x - Player.transform.position.x) < 1.5f)
            {
                if(JumpAttackMode == "")
                {
                    FallAttack = true;
                }

            }
        }

        if (FallAttack)
        {
            anim.SetTrigger("FallAttack");
            JumpAttackMode = "FallAttack";
            jump_tween.Kill();
            rigid.velocity = new Vector2(0, -10);
        }
        if (AirAttack)
        {
            JumpAttackMode = "AirAttack";
            JumpPower = 3;
            anim.SetTrigger("AirAttack");

        }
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
}
