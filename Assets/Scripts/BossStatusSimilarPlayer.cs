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

    public Slider HPSlider;
    PlayerControllerScript PlayerControllerScript;
    EnemyBossSimilarPlayerMoveScript enemy_boss_move;
    EnemyBossSimilarPlayerControllerScript enemy_boss_controller;
    PlayerStatus player_status;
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

    // Start is called before the first frame update
    private void Start()
    {
        anim = GetComponent<Animator>();
        rigid = GetComponent<Rigidbody2D>();
        PlayerControllerScript = GameObject.FindWithTag("Player").GetComponent<PlayerControllerScript>();
        enemy_boss_move = this.gameObject.GetComponent<EnemyBossSimilarPlayerMoveScript>();
        enemy_boss_controller = this.gameObject.GetComponent<EnemyBossSimilarPlayerControllerScript>();
        player_status = PlayerControllerScript.GetComponent<PlayerStatus>();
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
            Invoke("SceneMove", 2f);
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
    public void GardAttacked()
    {
        audio_play_script = GardSoundObject.GetComponent<AudioPlayScript>();
        if (enemy_boss_controller.BlockMode)
        {
            rigid.AddForce(new Vector2(-1 * this.transform.localScale.x * 3000, 100));
            audio_play_script.AudioPlay(0.5f);

            //çUåÇéÛÇØÇƒÇÈÇ∆Ç´ÅAÉKÅ[ÉhÇµÇƒÇ¢ÇΩÇÁ
        }
    }

    public void Attacked(float Attacked)
    {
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
        HPSlider.value = HP / 100.0f;

        rigid.AddForce(new Vector2(PlayerControllerScript.gameObject.transform.localScale.x * player_status.KnockPower.x, player_status.KnockPower.y));
    }
    void Dead()
    {
            anim.SetTrigger("Death");
            rigid.bodyType = RigidbodyType2D.Static;
            enemy_boss_controller.ResetAttacks();
            StartCoroutine(DestroyObject());
            this.gameObject.GetComponent<BoxCollider2D>().isTrigger = true;
            this.gameObject.tag = "Untagged";

    }

    void SceneMove()
    {
        SceneManager.LoadScene("BossStage2");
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

}
