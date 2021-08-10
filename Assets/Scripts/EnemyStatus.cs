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

    public bool Dead;

    public bool DeadAnimationExist;

    public Slider HPSlider;
    public PlayerSwordManControllerScript PlayerControllerScript;
    public PlayerGunManControllerScript PlayerGunManControllerScript;

    PlayerStatus player_status;
    PlayerStatusGunMan player_status_gun_man;

    EnemyAnimationChange enemy_animation_change;

    GameObject Player;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        anim = GetComponent<Animator>();
        rigid = GetComponent<Rigidbody2D>();
        
        PlayerControllerScript = Player.GetComponent<PlayerSwordManControllerScript>();
        PlayerGunManControllerScript = Player.GetComponent<PlayerGunManControllerScript>();


        player_status = Player.GetComponent<PlayerStatus>();
        player_status_gun_man = Player.GetComponent<PlayerStatusGunMan>();

        enemy_animation_change = this.gameObject.GetComponent<EnemyAnimationChange>();
        this.gameObject.transform.Find("Canvas").gameObject.GetComponent<Canvas>().worldCamera = Camera.main;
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

        if (HP <= 0)
        {
            rigid.velocity = Vector2.zero;
            if(DeadAnimationExist){
                if(enemy_animation_change != null){
                    enemy_animation_change.anim_status = EnemyAnimationChange.AnimationStatus.Death;
                }
            }
            Debug.Log("Dead!!!!");
            Invoke("Deaded", 1f);
        }
        if(enemy_animation_change == null)
        {
            anim.SetBool("Damage", Damage);
        }
        if (this.transform.position.y <= -30)
        {
            HP--;
        }
    }


    public void Attacked(float Attacked)
    {
        Damage = true;
        StartCoroutine(DamageFalse());
        HP -= Attacked;
        HPSlider.value = HP / 100.0f;
        if(PlayerControllerScript != null)
        {
            rigid.AddForce(new Vector2(PlayerControllerScript.gameObject.transform.localScale.x * player_status.KnockPower.x, player_status.KnockPower.y));
        }else if(PlayerGunManControllerScript != null)
        {
            rigid.AddForce(new Vector2(PlayerGunManControllerScript.gameObject.transform.localScale.x * player_status_gun_man.KnockPower.x, player_status_gun_man.KnockPower.y));
        }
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


}