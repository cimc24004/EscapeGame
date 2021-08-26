using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class GunBossControllerScript : MonoBehaviour
{
    GunBossMoveScript gun_boss_move;
    public bool GunHold;
    public bool GunAttack;
    public bool StrikeAttack;
    public bool KickAttack;
    public bool EscapeAndAttack;
    public bool GunAttackPermit;
    public float GunBulletCreateTime;
    public float EscapeAndAttackToPlayerTime; //何秒間攻撃するか。(終わったら走って逃げる。)
    Animator anim;
    float time;
    float time_2;
    public GameObject Bullet;
    public GameObject GunCreatePlace;
    public GameObject KickAttackObject;
    public GameObject StrikeAttackObject;
    GameObject Player;

    Toggle StrikeToggle;
    Toggle KickToggle;

    public float PlayerToEnemy;
    float PlayerFromBossDistance;
    public bool Dead;

    bool PlayerCollision;

    public bool PermitAll;

    public float AttackFireRange;

    public float AttackFireGoSpeed;

    GunBossStatusScript gun_boss_status;

    public GameObject GunHoldSound;
    AudioSource gun_hold_audio;

    Rigidbody2D rigid;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        Player = GameObject.FindWithTag("Player");
        StrikeToggle = StrikeAttackObject.GetComponent<Toggle>();
        KickToggle = KickAttackObject.GetComponent<Toggle>();
        gun_boss_move = this.gameObject.GetComponent<GunBossMoveScript>();
        gun_boss_status = GetComponent<GunBossStatusScript>();
        gun_hold_audio = GunHoldSound.GetComponent<AudioSource>();
        StrikeToggle.gameObject.SetActive(false);
        KickToggle.gameObject.SetActive(false);
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Player == null)
        {
            Player = GameObject.FindWithTag("Player");
        }
        if (!PermitAll)
        {
            return;
        }
        PlayerFromBossDistance = Vector2.Distance(this.transform.position, Player.transform.position);
        if(Player.transform.position.x - this.transform.position.x < 0)
        {
            PlayerToEnemy = -1;
        }else if(Player.transform.position.x - this.transform.position.x > 0)
        {
            PlayerToEnemy = 1;
        }
        if (Dead)
        {
            Destroy(this.gameObject);
            return;
        }
        if(PlayerFromBossDistance > AttackFireRange && !gun_boss_move.EscapeMode)
        {
            //プレイヤーとある程度離れたら銃を撃つ
            GunHold = true;
            GunAttack = true;
            gun_boss_move.WalkMode = false;
            gun_boss_move.RunMode = false;
        }else if(PlayerFromBossDistance < AttackFireRange && GunHold == false && GunAttack == false && !gun_boss_move.EscapeMode)
        {
            //プレイヤーから近かったら離れるために走る！
            gun_boss_move.RunMode = true;
            GunHold = false;
            GunAttack = false;
            this.transform.localScale = new Vector2(PlayerToEnemy * -1, this.transform.localScale.y);
        }
        if (KickAttack)
        {
            KickToggle.isOn = true;
            rigid.WakeUp();
            anim.SetBool("KickAttack", true);
            if (EscapeAndAttack)
            {
                time_2 += Time.deltaTime;
                if(time_2 > EscapeAndAttackToPlayerTime)
                {
                    //攻撃したら即座に走って逃げるぜ！
                    gun_boss_move.EscapeMode = false;
                    this.transform.localScale = new Vector2(PlayerToEnemy, this.transform.localScale.y);
                    gun_boss_move.RunMode = true;
                    EscapeAndAttack = false;
                    KickAttack = false;
                    time_2 = 0;
                }
            }
            else
            {
                gun_boss_move.MoveMode = false;
            }
        }
        else
        {
            KickToggle.isOn = false;
            anim.SetBool("KickAttack", false);
            gun_boss_move.MoveMode = true;
        }

        if (StrikeAttack)
        {
            StrikeToggle.isOn = true;
            rigid.WakeUp();
            anim.SetBool("StrikeAttack", true);
            if (EscapeAndAttack)
            {
                time_2 += Time.deltaTime;
                if (time_2 > EscapeAndAttackToPlayerTime)
                {
                    gun_boss_move.EscapeMode = false;

                    this.transform.localScale = new Vector2(PlayerToEnemy, this.transform.localScale.y);
                    gun_boss_move.RunMode = true;
                    EscapeAndAttack = false;
                    StrikeAttack = false;

                    time_2 = 0;
                }
            }
            else
            {
                gun_boss_move.MoveMode = false;
            }
        }
        else
        {
            StrikeToggle.isOn = false;
            anim.SetBool("StrikeAttack", false);
            gun_boss_move.MoveMode = true;
        }

        //銃を構えていないと発砲できません。
        {
            if (GunHold)
            {
                if (GunAttack && GunAttackPermit)
                {
                    time += Time.deltaTime;
                    if (time > GunBulletCreateTime)
                    {
                        anim.SetTrigger("GunAttack");
                        time = 0;
                    }
                }
                gun_boss_move.MoveMode = false;
            }
            else
            {
                gun_boss_move.MoveMode = true;
            }
        }

        anim.SetBool("GunHold", GunHold);
    }

    public void BulletCreate()
    {
        this.transform.localScale = new Vector2(PlayerToEnemy, this.transform.localScale.y);
        GameObject b = Instantiate(Bullet, GunCreatePlace.transform.position, Quaternion.identity);
        b.GetComponent<BulletScript>().StatusSet(this.transform.localScale.x, AttackFireGoSpeed,gun_boss_status.Attack_fire, gun_boss_status.BulletKnockPower, MineNameOfBullet.Boss);
    }

    public void GunHoldAudioPlay()
    {
        gun_hold_audio.Play();
    }
}
