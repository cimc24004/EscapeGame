using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    public float speed;
    float PlayerToEnemy;
    public float x;
    bool go;
    GameObject GameController;
    GameControllerScript game_controller_script;
    Rigidbody2D rigid;
    PlayerStatus player_status;
    PlayerStatusGunMan player_status_gun_man;
    BossControllerOfBossGet boss_get_script;
    GunBossStatusScript gun_boss_status;
    // Start is called before the first frame update
    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
        player_status = GameObject.FindWithTag("Player").gameObject.GetComponent<PlayerStatus>();
        GameController = GameObject.FindWithTag("GameController");
        game_controller_script = GameController.GetComponent<GameControllerScript>();
        player_status_gun_man = GameObject.FindWithTag("Player").gameObject.GetComponent<PlayerStatusGunMan>();
        if (GameObject.FindWithTag("BossController") != null)
        {
            boss_get_script = GameObject.FindWithTag("BossController").GetComponent<BossControllerOfBossGet>();
            gun_boss_status = boss_get_script.BossGet.GetComponent<GunBossStatusScript>();
        }


    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (go)
        {
            rigid.velocity = Vector2.right * x * speed * Time.deltaTime;
            if(this.transform.position.x > 1000 || this.transform.position.x < -1000 )
            {
                Destroy(this.gameObject);
            }
        }
    }
    
    public void DirectionAndSpeedSet(float x, float speed)
    {
        this.x = x;
        this.speed = speed;
        go = true;

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(game_controller_script.player_now_skin == GameControllerScript.PlayerNowSkin.SwordMan)
        {
            player_status = GameObject.FindWithTag("Player").gameObject.GetComponent<PlayerStatus>();
            player_status_gun_man = GameObject.FindWithTag("Player").gameObject.GetComponent<PlayerStatusGunMan>();
            //Debug.Log(collision.gameObject);
            if (collision.gameObject.tag == "GardObject")
            {

            }
            if (collision.gameObject.tag == "Player")
            {
                //player_status.BlockDefenseHere = false;
                if(gun_boss_status != null)
                {
                    if (player_status != null)
                    {
                        if (player_status.BlockDefenseHere == false)
                        {
                            player_status.Attacked(gun_boss_status.Attack_fire, Vector2.zero);
                        }
                        player_status.BlockDefenseHere = false;
                    }
                    else if (player_status_gun_man != null)
                    {
                        player_status_gun_man.Attacked(gun_boss_status.Attack_fire, Vector2.zero);
                    }
                }


                Destroy(this.gameObject);
            }
        }


    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

    }
    private void OnCollisionTrigger2D(Collision2D collision)
    {

    }
}
