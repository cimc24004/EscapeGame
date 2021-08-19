using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum MineNameOfBullet
{
    Player,
    Boss,
    Enemy
}
public class BulletScript : MonoBehaviour
{
    public float speed;
    float PlayerToEnemy;
    public float x;
    bool go;
    GameObject GameController;
    GameObject BossController;
    GameObject Player;

    GameControllerScript game_controller_script;
    Rigidbody2D rigid;
    PlayerStatus player_status;
    PlayerStatusGunMan player_status_gun_man;
    
    BossControllerOfBossGet boss_get_script;
    GunBossStatusScript gun_boss_status;
    BossStatusSimilarPlayer boss_status_similar_player;

    KingBossStatusScript king_boss_status;

    MineNameOfBullet mine_name;
    // Start is called before the first frame update
    void Start()
    {

        rigid = GetComponent<Rigidbody2D>();
        Player = GameObject.FindWithTag("Player");

        player_status = Player.gameObject.GetComponent<PlayerStatus>();
        player_status_gun_man = Player.gameObject.GetComponent<PlayerStatusGunMan>();

        GameController = GameObject.FindWithTag("GameController");
        game_controller_script = GameController.GetComponent<GameControllerScript>();



        BossController = GameObject.FindWithTag("BossController");


        if (BossController != null)
        {
            boss_get_script = BossController.GetComponent<BossControllerOfBossGet>();
            gun_boss_status = boss_get_script.BossGet.GetComponent<GunBossStatusScript>();
            boss_status_similar_player = boss_get_script.BossGet.GetComponent<BossStatusSimilarPlayer>();
            king_boss_status = boss_get_script.BossGet.GetComponent<KingBossStatusScript>();
        }

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (go)
        {
            rigid.velocity = Vector2.right * x * speed;
            if(this.transform.position.x > 1000 || this.transform.position.x < -1000 )
            {
                Destroy(this.gameObject);
            }
        }
    }
    
    public void DirectionAndSpeedSet(float x, float speed, MineNameOfBullet mine_name)
    {
        this.x = x;
        this.speed = speed;
        go = true;
        this.mine_name = mine_name;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (mine_name == MineNameOfBullet.Player)
        {
            if (collision.gameObject.tag == "Boss")
            {
                if (gun_boss_status != null)
                {
                    gun_boss_status.Attacked(player_status_gun_man.Attack_fire);
                }
                if (boss_status_similar_player != null)
                {
                    boss_status_similar_player.Attacked(player_status_gun_man.Attack_fire);
                }else if(king_boss_status != null){
                    king_boss_status.Attacked(player_status_gun_man.Attack_fire);
                }
                Destroy(this.gameObject);
            }
            if (collision.gameObject.tag == "Enemy")
            {
                EnemyStatus enemy_status = collision.gameObject.GetComponent<EnemyStatus>();
                if(enemy_status == null)
                {
                    enemy_status = collision.gameObject.transform.parent.gameObject.GetComponent<EnemyStatus>();
                }
                if(enemy_status != null)
                {
                    enemy_status.Attacked(player_status_gun_man.Attack_fire);
                }
                Destroy(this.gameObject);
            }
        }
        if(mine_name == MineNameOfBullet.Boss || mine_name == MineNameOfBullet.Enemy)
        {
            if (collision.gameObject.tag == "Player")
            {
                //player_status.BlockDefenseHere = false;
                if (gun_boss_status != null)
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
