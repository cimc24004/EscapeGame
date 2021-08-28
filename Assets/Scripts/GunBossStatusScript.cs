using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GunBossStatusScript : MonoBehaviour
{
    public bool Damage = false;
    Animator anim;
    Rigidbody2D rigid;
    public float HP;

    GameObject Player;

    public Image ImageIntoHP;
    PlayerSwordManControllerScript PlayerControllerScript;
    PlayerGunManControllerScript player_gun_man_controller;

    GunBossMoveScript enemy_boss_move;
    GunBossControllerScript enemy_boss_controller;
    PlayerStatus player_status;
    BossControllerOfGunMan gun_man_boss_controller;
    public static GunBossStatusScript gun_boss_status;

    AudioPlayScript audio_play_script;
    public GameObject GardSoundObject;

    public bool isGardCollision = false;

    bool animation_mode = false;

    public float KnockedPower;
    public Vector2 KnockPower;

    public Vector2 BulletKnockPower;

    public float Defense;
    public float DefenseBlock;

    public float Attack_fire;
    public float Attack_kick;
    public float Attack_strike;
    private bool once = false;

    public bool SpecialAttackMode;

    public enum AttackStatus
    {
        Strike,
        Kick,
        Fire,
        None
    }

    public AttackStatus attack_status;
    // Start is called before the first frame update
    private void Start()
    {
        anim = GetComponent<Animator>();
        rigid = GetComponent<Rigidbody2D>();
        enemy_boss_move = this.gameObject.GetComponent<GunBossMoveScript>();
        enemy_boss_controller = this.gameObject.GetComponent<GunBossControllerScript>();
        Player = GameObject.FindWithTag("Player");
        PlayerControllerScript = Player.GetComponent<PlayerSwordManControllerScript>();
        player_gun_man_controller = Player.GetComponent<PlayerGunManControllerScript>();
        gun_man_boss_controller = GameObject.FindWithTag("BossController").GetComponent<BossControllerOfGunMan>();

        AttackColliderEvent KickColiderEvent = enemy_boss_controller.KickAttackObject.GetComponent<AttackColliderEvent>();
        AttackColliderEvent StrikeColiderEvent = enemy_boss_controller.StrikeAttackObject.GetComponent<AttackColliderEvent>();

        KickColiderEvent.Attack = this.Attack_kick;
        StrikeColiderEvent.Attack = this.Attack_strike;

        KickColiderEvent.KnockPower = this.KnockPower;
        StrikeColiderEvent.KnockPower = this.KnockPower;     
        
    }
    private void Awake()
    {
        gun_boss_status = this;
    }

    // Update is called once per frame
    void Update()
    {
        if(Player == null)
        {
            Player = GameObject.FindWithTag("Player");
        }
        if(PlayerControllerScript == null && player_gun_man_controller == null)
        {
            PlayerControllerScript = Player.GetComponent<PlayerSwordManControllerScript>();
            player_gun_man_controller = Player.GetComponent<PlayerGunManControllerScript>();
        }
        if (enemy_boss_move.RollNowMode)
        {
            return;
        }
        if (enemy_boss_controller.Dead)
        {
            return;
        }
        if (HP <= 0 && !enemy_boss_controller.Dead && !once)
        {
            //Ž€‚ñ‚¾‚ç
            enemy_boss_controller.Dead = true;
            anim.SetTrigger("Dead");
            //Invoke("Dead", 1f);
            once = true;
        }
        if (Damage && !enemy_boss_controller.Dead)
        {
            //ƒ_ƒ[ƒW‚ðŽó‚¯‚½‚ç
            anim.SetTrigger("Hurt");
            StartCoroutine(HurtFalse());
        }
    }

    IEnumerator HurtFalse()
    {
        yield return new WaitForSeconds(0.1f);
        Damage = false;
        enemy_boss_controller.GunAttack = false;
        enemy_boss_controller.GunHold = false;
        enemy_boss_move.RollGoMode = true;
    }
    void Dead()
    {
        Destroy(this.gameObject);
    }

    public void AttackToPlayer(AttackStatus attack_status)
    {
        if(attack_status == AttackStatus.Fire)
        {
            enemy_boss_controller.GunHold = true;
            enemy_boss_controller.GunAttack = true;
            enemy_boss_controller.StrikeAttack = false;
            enemy_boss_controller.KickAttack = false;
        }
        else if(attack_status == AttackStatus.Kick)
        {
            enemy_boss_controller.KickAttack = true;
            enemy_boss_controller.StrikeAttack = false;
            enemy_boss_controller.GunHold = false;
            enemy_boss_controller.GunAttack = false;
        }
        else if(attack_status == AttackStatus.Strike)
        {
            enemy_boss_controller.StrikeAttack = true;
            enemy_boss_controller.KickAttack = false;
            enemy_boss_controller.GunHold = false;
            enemy_boss_controller.GunAttack = false;
        }
        else if(attack_status == AttackStatus.None)
        {
            enemy_boss_controller.GunHold = false;
            enemy_boss_controller.GunAttack = false;
            enemy_boss_controller.KickAttack = false;
            enemy_boss_controller.StrikeAttack = false;
        }
    }
    public void Attacked(float Attacked)
    {
        if (enemy_boss_controller.Dead)
        {
            return;
        }
        int i = Random.Range(1, 6);
        if(PlayerControllerScript != null)
        {
            if (i == 1)
            {
                enemy_boss_move.RollGoMode = true;
                PlayerControllerScript.AttackColliderMode = false;
                return;
            }
            PlayerControllerScript.AttackColliderMode = true;
            HP -= Attacked - Defense;
            ImageIntoHP.fillAmount = HP / 100.0f;
        }else if(player_gun_man_controller != null)
        {
            if (i == 1)
            {
                enemy_boss_move.RollGoMode = true;
                player_gun_man_controller.AttackColliderMode = false;
                return;
            }
            player_gun_man_controller.AttackColliderMode = true;
            HP -= Attacked - Defense;
            ImageIntoHP.fillAmount = HP / 100.0f;
        }

    }
}
