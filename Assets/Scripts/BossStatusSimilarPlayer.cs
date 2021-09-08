using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class BossStatusSimilarPlayer : MonoBehaviour
{
    public bool Damage = false;
    Animator anim;
    Rigidbody2D rigid;
    public float HP;

    public Image HpImageInto;
    PlayerSwordManControllerScript PlayerSwordManControllerScript;
    PlayerGunManControllerScript PlayerGunManControllerScript;
    EnemyBossSimilarPlayerMoveScript enemy_boss_move;
    EnemyBossSimilarPlayerControllerScript enemy_boss_controller;
    PlayerStatus player_status;
    PlayerStatusGunMan player_status_gun_man;
    AudioPlayScript audio_play_script;
    public GameObject GardSoundObject;

    public bool isGardCollision = false;

    bool animation_mode = false;

    public float KnockedPower;
    public Vector2 KnockPower;

    public float Defense;
    public float DefenseBlock;

    public float Attack;
    private bool once = false;

    GameObject GameController;

    GameObject Player;

    GameControllerScript game_controller_script;

    public GameObject[] AttackColiders;

    // Start is called before the first frame update
    private void Start()
    {
        anim = GetComponent<Animator>();
        rigid = GetComponent<Rigidbody2D>();
        Player = GameObject.FindWithTag("Player");
        PlayerSwordManControllerScript = Player.GetComponent<PlayerSwordManControllerScript>();
        PlayerGunManControllerScript = Player.GetComponent<PlayerGunManControllerScript>();
        
        enemy_boss_move = this.gameObject.GetComponent<EnemyBossSimilarPlayerMoveScript>();
        enemy_boss_controller = this.gameObject.GetComponent<EnemyBossSimilarPlayerControllerScript>();
        
        GameController = GameObject.FindWithTag("GameController");
        game_controller_script = GameController.GetComponent<GameControllerScript>();

        if(game_controller_script.player_now_skin == GameControllerScript.PlayerNowSkin.GunMan)
        {
            player_status_gun_man = Player.GetComponent<PlayerStatusGunMan>();
        }else if(game_controller_script.player_now_skin == GameControllerScript.PlayerNowSkin.SwordMan)
        {
            player_status = Player.GetComponent<PlayerStatus>();
        }
        Debug.Log(AttackColiders);
        foreach(GameObject AttackColider in AttackColiders){
            Debug.Log("AttackColider --alllll");
            AttackColliderEvent attack_colider_event = AttackColider.GetComponent<AttackColliderEvent>();
            attack_colider_event.Attack = this.Attack;
            attack_colider_event.KnockPower = this.KnockPower;
        }
    }

    private void Update()
    {
        if (enemy_boss_move.RollMode)
        {
            return;
        }
        if (HP <= 0 && !enemy_boss_controller.Dead && !once)
        {
            enemy_boss_controller.Dead = true;

            Invoke("Dead", 1f);
            once = true;

        }
        if (Damage)
        {
            anim.SetBool("Hurt", true);
            StartCoroutine(DamageFalse());
        }
        if (isGardCollision)
        {
            isGardCollision = false;
        }
    }
    public void GardAttacked(Vector2 KnockPower)
    {
        audio_play_script = GardSoundObject.GetComponent<AudioPlayScript>();
        if (enemy_boss_controller.BlockMode)
        {
            rigid.velocity = (new Vector2(-1 * this.transform.localScale.x * KnockPower.x, KnockPower.y));
            audio_play_script.AudioPlay(0.5f);
            StartCoroutine(ResetVelocity());
            //çUåÇéÛÇØÇƒÇÈÇ∆Ç´ÅAÉKÅ[ÉhÇµÇƒÇ¢ÇΩÇÁ
        }
    }

    public void Attacked(float Attacked)
    {
        Debug.Log(enemy_boss_controller);
        Debug.Log(enemy_boss_move);
        if (enemy_boss_controller.Dead || enemy_boss_move.RollMode)
        {
            return;
        }
        enemy_boss_controller.ResetAttacks();
        Damage = true;
        if (enemy_boss_controller.BlockMode)
        {
            HP -= 0;
        }
        else
        {
            HP -= (Attacked - Defense);
        }
        if(HpImageInto != null){
            HpImageInto.fillAmount = HP / 100.0f;
        }
        if(PlayerSwordManControllerScript != null)
        {
            rigid.AddForce(new Vector2(PlayerSwordManControllerScript.gameObject.transform.localScale.x * player_status.KnockPower.x, player_status.KnockPower.y));
        }else if(PlayerGunManControllerScript != null)
        {
            rigid.AddForce(new Vector2(PlayerGunManControllerScript.gameObject.transform.localScale.x * player_status_gun_man.KnockPower.x, player_status_gun_man.KnockPower.y));
        }
    }
    void Dead()
    {
        anim.SetTrigger("Death");
        rigid.bodyType = RigidbodyType2D.Static;
        enemy_boss_controller.ResetAttacks();
        StartCoroutine(DestroyObject());
        // this.gameObject.GetComponent<BoxCollider2D>().isTrigger = true;
        this.gameObject.tag = "Untagged";

    }

    IEnumerator DestroyObject()
    {
        yield return new WaitForSeconds(1.5f);
        Destroy(this.gameObject);
    }
    IEnumerator DamageFalse()
    {
        yield return new WaitForSeconds(0.5f);
        enemy_boss_move.MoveMode = true;
        Damage = false;
    }

    public IEnumerator ResetVelocity(){
        yield return new WaitForSeconds(0.1f);
        rigid.velocity = Vector2.zero;
    }
}
