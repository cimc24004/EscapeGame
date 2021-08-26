using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
public class KingBossStatusScript : MonoBehaviour
{
    public static KingBossStatusScript king_boss_status;
    public bool Damage = false;
    Animator anim;
    Rigidbody2D rigid;
    public float HP;

    public Image HpIntoImage;
    PlayerSwordManControllerScript PlayerSwordManControllerScript;
    PlayerGunManControllerScript PlayerGunManControllerScript;
    KingBossMoveScript enemy_boss_move;
    KingBossControllerScript enemy_boss_controller;
    PlayerStatus player_status;
    PlayerStatusGunMan player_status_gun_man;
    AudioPlayScript audio_play_script;
    GameObject Player;
    GameObject GameController;
    GameControllerScript game_controller_script;
    public bool isGardCollision = false;

    bool animation_mode = false;

    public float KnockedPower;
    public Vector2 KnockPower;

    public float Defense;
    public float DefenseBlock;

    public float Attack;

    private bool once = false;

    public bool AttackedPermit;

    public GameObject[] AttackColiders;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        rigid = GetComponent<Rigidbody2D>();
        Player = GameObject.FindWithTag("Player");
        PlayerSwordManControllerScript = Player.GetComponent<PlayerSwordManControllerScript>();
        PlayerGunManControllerScript = Player.GetComponent<PlayerGunManControllerScript>();
        enemy_boss_move = this.gameObject.GetComponent<KingBossMoveScript>();
        enemy_boss_controller = this.gameObject.GetComponent<KingBossControllerScript>();
        GameController = GameObject.FindWithTag("GameController");
        game_controller_script = GameController.GetComponent<GameControllerScript>();
        player_status_gun_man = Player.GetComponent<PlayerStatusGunMan>();
        player_status = Player.GetComponent<PlayerStatus>();
        
        foreach(GameObject AttackColider in AttackColiders){
            AttackColliderEvent attack_colider_event = AttackColider.GetComponent<AttackColliderEvent>();

            attack_colider_event.Attack = this.Attack;
            attack_colider_event.KnockPower = this.KnockPower;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(HP < 0 && !once){
            anim.SetTrigger("Death");
            Dead();
            once = true;
        }   
    }

    private void Awake() {
        king_boss_status = this;
    }

    public void Attacked(float Attacked)
    {
        if(enemy_boss_controller.LightingGO){
            enemy_boss_controller.LightingReset();
        }


        if(!AttackedPermit){
            return;
        }
        int random = Random.Range(0, 3);
        enemy_boss_controller.ResetAttacks();
        if(random == 0){
            enemy_boss_move.Teleport = true;
        }
        Damage = true;
        HP -= (Attacked - Defense);
        HpIntoImage.DOFillAmount(HP / 100.0f, 0.1f).SetEase(Ease.Linear);
        if(HP > 0){
            anim.SetTrigger("Hurt");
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
        rigid.bodyType = RigidbodyType2D.Static;
        enemy_boss_controller.ResetAttacks();
        StartCoroutine(DestroyObject());
        // this.gameObject.GetComponent<BoxCollider2D>().isTrigger = true;
        this.gameObject.tag = "Untagged";
    }
    public void DamageFalseFromAnimation(){
        Damage = false;
    }
    IEnumerator DestroyObject(){
        yield return new WaitForSeconds(1f);
        Destroy(this.gameObject);
    }
}
