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

    public Vector2 KnockPower;

    public float Attack;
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
        }
        gun_boss_status = GameObject.FindWithTag("Boss").GetComponent<GunBossStatusScript>();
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
    
    public void StatusSet(float x, float speed,float Attack,Vector2 knockPower, MineNameOfBullet mine_name)
    {
        this.x = x;
        this.speed = speed;
        go = true;
        this.KnockPower = knockPower;
        this.mine_name = mine_name;
        this.Attack = Attack;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (mine_name == MineNameOfBullet.Player)
        {
            if (collision.gameObject.tag == "Boss")
            {
                gun_boss_status = collision.gameObject.GetComponent<GunBossStatusScript>();
                boss_status_similar_player = collision.gameObject.GetComponent<BossStatusSimilarPlayer>();
                king_boss_status = collision.gameObject.GetComponent<KingBossStatusScript>();
                if (gun_boss_status != null)
                {
                    gun_boss_status.Attacked(Attack);
                }
                if (boss_status_similar_player != null)
                {
                    boss_status_similar_player.Attacked(Attack);
                }
                if(king_boss_status != null){
                    king_boss_status.Attacked(Attack);
                }
                Destroy(this.gameObject);
            }
            if (collision.gameObject.tag == "Enemy")
            {
                EnemyStatus enemy_status = collision.gameObject.GetComponent<EnemyStatus>();
                if(enemy_status == null)
                {
                    enemy_status = collision.gameObject.GetComponent<EnemyStatus>();
                }
                if(enemy_status != null)
                {
                    enemy_status.Attacked(Attack, this.KnockPower);
                }
                Destroy(this.gameObject);
            }
        }
        if(mine_name == MineNameOfBullet.Boss || mine_name == MineNameOfBullet.Enemy)
        {

            if (collision.gameObject.tag == "Player")
            {
                player_status = collision.gameObject.GetComponent<PlayerStatus>();
                player_status_gun_man = collision.gameObject.GetComponent<PlayerStatusGunMan>();
                //player_status.BlockDefenseHere = false;
                if (gun_boss_status != null)
                {
                    if (player_status != null)
                    {
                        if (player_status.BlockDefenseHere == false)
                        {
                            player_status.Attacked(Attack, KnockPower);
                        }
                    }
                    else if (player_status_gun_man != null)
                    {
                        player_status_gun_man.Attacked(Attack, KnockPower);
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
