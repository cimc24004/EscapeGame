using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunBossMoveScript : MonoBehaviour
{
    public bool MoveMode;
    public bool WalkMode;
    public bool RunMode;

    public bool RollGoMode;
    public bool RollNowMode;
    public float Speed;
    public float SpeedUp;
    public float SpeedInit;

    public float JumpFlap;

    public bool JumpMode;

    public GameObject GroundCheck;

    Animator anim;
    Rigidbody2D rigid;
    GroundCheckScript ground_check_script;
    GunBossStatusScript gun_boss_status_script;
    GunBossControllerScript gun_boss_controller;
    float JumpPermitTime;

    GameObject Player;

    public bool EscapeMode;
    // Start is called before the first frame update
    void Start()
    {
        SpeedInit = Speed;
        anim = GetComponent<Animator>();
        rigid = GetComponent<Rigidbody2D>();
        ground_check_script = GroundCheck.GetComponent<GroundCheckScript>();
        gun_boss_status_script = GetComponent<GunBossStatusScript>();
        gun_boss_controller = GetComponent<GunBossControllerScript>();
        Player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if(Player == null)
        {
            Player = GameObject.FindWithTag("Player");
        }
        if (!MoveMode)
        {
            return;
        }
        if(!RollNowMode && !EscapeMode)
        {
            if (WalkMode)
            {
                rigid.velocity = new Vector2(Speed * this.transform.localScale.x, 0);
            }else if (RunMode)
            {
                rigid.velocity = new Vector2(SpeedUp * this.transform.localScale.x, 0);
            }
            else
            {
                rigid.velocity = new Vector2(0, 0);
            }
        }
        if (RollGoMode)
        {
            if (!RollNowMode)
            {
                this.transform.localScale = new Vector2(gun_boss_controller.PlayerToEnemy, this.transform.localScale.y);
                this.gameObject.layer = LayerMask.NameToLayer("Roll");
                rigid.AddForce(Vector2.right * this.transform.localScale.x * 600);
                RunMode = false;
                WalkMode = false;
                anim.SetTrigger("Roll");
                RollNowMode = true;
                MoveMode = false;
            }
        }
        if (JumpMode && !RollNowMode && ground_check_script.Ground)
        {
            JumpPermitTime += Time.deltaTime;
            if(JumpPermitTime > 0.5f)
            {
                rigid.AddForce(Vector2.up * JumpFlap);
                anim.SetBool("Jump", JumpMode);
                JumpPermitTime = 0;
            }
            else
            {
                anim.SetBool("Jump", false);
            }
        }
        else
        {
            anim.SetBool("Jump", false);
        }
        anim.SetBool("Walk", WalkMode);
        anim.SetBool("Run", RunMode);
    }

    public void RollReset()
    {
        this.gameObject.layer = LayerMask.NameToLayer("Enemy");
        EscapeMode = true;
        this.transform.localScale = new Vector2(gun_boss_controller.PlayerToEnemy, this.transform.localScale.y);
        RunMode = true;
        WalkMode = false;

        gun_boss_controller.EscapeAndAttack = true;
        int i = Random.Range(1, 3);
        if (i == 1)
        {
            gun_boss_status_script.AttackToPlayer(GunBossStatusScript.AttackStatus.Strike);
        }
        else if(i == 2)
        {
            gun_boss_status_script.AttackToPlayer(GunBossStatusScript.AttackStatus.Kick);
        }
        RollNowMode = false;
        RollGoMode = false;
    }
}
