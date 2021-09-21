using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class EnemyStatus : MonoBehaviour
{
    public bool Damage = false;
    Animator anim;
    Rigidbody2D rigid;
    public float HP;
    public float Attack;

    public float Defense;
    public bool Dead;

    public bool DeadAnimationExist;

    public PlayerSwordManControllerScript PlayerControllerScript;
    public PlayerGunManControllerScript PlayerGunManControllerScript;
    ChaseToPlayer chase_to_player;
    public Vector2 KnockPower = new Vector2(0.9f, 0.9f);

    public Vector2 KnockedPowerDefense;

    public GameObject[] AttackColliders;
    PlayerStatus player_status;
    PlayerStatusGunMan player_status_gun_man;

    EnemyAnimationChange enemy_animation_change;

    GameObject Player;


    public bool AttackedPermit = true;
    public float AttackedPermitTime = 0.5f;

    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        anim = GetComponent<Animator>();
        rigid = GetComponent<Rigidbody2D>();
        
        PlayerControllerScript = Player.GetComponent<PlayerSwordManControllerScript>();
        PlayerGunManControllerScript = Player.GetComponent<PlayerGunManControllerScript>();

        chase_to_player = this.gameObject.GetComponent<ChaseToPlayer>();

        player_status = Player.GetComponent<PlayerStatus>();
        player_status_gun_man = Player.GetComponent<PlayerStatusGunMan>();

        enemy_animation_change = this.gameObject.GetComponent<EnemyAnimationChange>();

        foreach(GameObject AttackColider in AttackColliders){
            AttackColliderEvent attack_colider_event = AttackColider.GetComponent<AttackColliderEvent>();
            attack_colider_event.Attack = this.Attack;
            attack_colider_event.KnockPower = this.KnockPower;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Player == null)
        {
            Player = GameObject.FindWithTag("Player");
        }
        if (PlayerControllerScript == null && PlayerGunManControllerScript == null && player_status == null && player_status_gun_man == null)
        {
            PlayerControllerScript = Player.GetComponent<PlayerSwordManControllerScript>();
            PlayerGunManControllerScript = Player.GetComponent<PlayerGunManControllerScript>();
            player_status = Player.GetComponent<PlayerStatus>();
            player_status_gun_man = Player.GetComponent<PlayerStatusGunMan>();

        }
        // rigid.WakeUp();
        if (HP <= 0)
        {
            rigid.velocity = Vector2.zero;
            if(DeadAnimationExist){
                if(enemy_animation_change != null){
                    enemy_animation_change.anim_status = EnemyAnimationChange.AnimationStatus.Death;
                }else{
                    anim.SetTrigger("Death");
                }
            }
            Invoke("Deaded", 1f);
        }
        anim.SetBool("Damage", Damage);
        if (this.transform.position.y <= -30)
        {
            HP--;
        }
    }


    public void Attacked(float Attacked, Vector2 KnockPower)
    {
        if(!AttackedPermit){
            return;
        }
        Debug.Log("Attacked-------------");
        Debug.Log("KnockPower: Of Attacked"  + KnockPower);
        Damage = true;
        StartCoroutine(DamageFalse());
        HP -= Attacked - Defense;
        Vector2 KnockedPower = new Vector2(this.transform.localScale.x * -1 * KnockPower.x - (KnockPower.x * KnockedPowerDefense.x), KnockPower.y - (KnockPower.y * KnockedPowerDefense.y));
        // 5 - (5 * 0.1f);
        rigid.velocity = KnockedPower;
        AttackedPermit = false;
        StartCoroutine(AttackedPermitModeChange(true, AttackedPermitTime));
    }

    void Deaded()
    {
        Destroy(this.gameObject);
    }

    IEnumerator DamageFalse()
    {
        yield return new WaitForSeconds(0.5f);
        Damage = false;
    }

    IEnumerator MoveTrue(){
        yield return new WaitForSeconds(0.5f);
        chase_to_player.WalkMode = true;
    }
    private IEnumerator AttackedPermitModeChange(bool change, float time){
        yield return new WaitForSeconds(time);
        AttackedPermit = change;
        rigid.velocity = Vector2.zero;
    }
}