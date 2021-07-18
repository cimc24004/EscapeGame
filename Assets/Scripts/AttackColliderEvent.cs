using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AttackColliderEvent : MonoBehaviour
{
    [SerializeField]
    public enum AttackToOr
    {
        Enemy,
        Player,
        Boss
    }
    public enum MineStatus
    {
        Player,
        Enemy,
        Boss
    }
    public AttackToOr Attackto_or;
    public MineStatus mine_status;
    public Vector2 ColliderOffSet;
    public Vector2 ColliderSize;

    BoxCollider2D boxCollider;
    PlayerSwordManControllerScript PlayerControllerScript;
    PlayerGunManControllerScript PlayerGunManControllerScript;

    EnemyBossSimilarPlayerControllerScript EnemyBossSimilarPlayerControllerScript;
    PlayerStatus player_status;
    PlayerStatusGunMan player_status_gun_man;

    EnemyStatus enemy_status;
    BossStatusSimilarPlayer boss_status_player_similar;
    GunBossStatusScript gun_boss_status;
    GameControllerScript game_controller_script;

    public GameObject ExplosionObject;
    public GameObject EnemyObject;

    GameObject Player;
    GameObject GameController;

    // Start is called before the first frame update
    void Start()
    {
        boxCollider = this.gameObject.GetComponent<BoxCollider2D>();
        ColliderOffSet = boxCollider.offset;
        ColliderSize = boxCollider.size;
        GameController = GameObject.FindWithTag("GameController");

        game_controller_script = GameController.GetComponent<GameControllerScript>();
        Player = GameObject.FindWithTag("Player");
        if(game_controller_script.player_now_skin == GameControllerScript.PlayerNowSkin.SwordMan)
        {
            PlayerControllerScript = Player.GetComponent<PlayerSwordManControllerScript>();
        }else if(game_controller_script.player_now_skin == GameControllerScript.PlayerNowSkin.GunMan)
        {
            PlayerGunManControllerScript = Player.GetComponent<PlayerGunManControllerScript>();
        }

        if (AttackToOr.Boss == Attackto_or || AttackToOr.Enemy == Attackto_or)
        {
            if(mine_status == MineStatus.Player)
            {
                this.gameObject.SetActive(false);
                player_status = Player.GetComponent<PlayerStatus>();
                player_status_gun_man = Player.GetComponent<PlayerStatusGunMan>();
            }
        }else if(AttackToOr.Player == Attackto_or)
        {
            if(mine_status == MineStatus.Boss)
            {
                EnemyBossSimilarPlayerControllerScript = EnemyBossSimilarPlayerControllerScript.enemy_boss_controller;
                boss_status_player_similar = EnemyBossSimilarPlayerControllerScript.enemy_boss_controller.gameObject.GetComponent<BossStatusSimilarPlayer>();
                gun_boss_status = GunBossStatusScript.gun_boss_status;
            }else if(mine_status == MineStatus.Enemy)
            {

            }

        }
    }

    // Update is called once per frame
    void Update()
    {
        if (PlayerControllerScript == null && player_status == null && PlayerGunManControllerScript == null && player_status_gun_man == null)
        {
            Debug.Log("PlayerOneMoreFind!!!!!!!!!!!!");
            Player = GameObject.FindWithTag("Player");
            if (AttackToOr.Boss == Attackto_or || AttackToOr.Enemy == Attackto_or)
            {
                if (mine_status == MineStatus.Player)
                {
                    player_status = Player.GetComponent<PlayerStatus>();
                    player_status_gun_man = Player.GetComponent<PlayerStatusGunMan>();
                }
            }
            else if (AttackToOr.Player == Attackto_or)
            {
                if (mine_status == MineStatus.Boss)
                {
                    EnemyBossSimilarPlayerControllerScript = EnemyBossSimilarPlayerControllerScript.enemy_boss_controller;
                    boss_status_player_similar = EnemyBossSimilarPlayerControllerScript.enemy_boss_controller.gameObject.GetComponent<BossStatusSimilarPlayer>();
                    gun_boss_status = GunBossStatusScript.gun_boss_status;
                }
                else if (mine_status == MineStatus.Enemy)
                {

                }

            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (mine_status == MineStatus.Player)
        {
            if (collision.CompareTag("Enemy"))
            {
                enemy_status = collision.gameObject.GetComponent<EnemyStatus>();
                if (enemy_status != null)
                {
                    if (PlayerControllerScript != null)
                    {
                        PlayerControllerScript.AttackColliderMode = true;
                    }
                    else if(PlayerGunManControllerScript != null)
                    {
                        PlayerGunManControllerScript.AttackColliderMode = true;
                    }

                    enemy_status.Damage = true;
                    collision.gameObject.GetComponent<AudioSource>().Play();
                    collision.gameObject.GetComponent<ChaseToPlayer>().WalkMode = false;
                    if(player_status != null)
                    {
                        if (player_status.SpecialAttackMode)
                        {
                            Instantiate(ExplosionObject, collision.gameObject.transform.position, Quaternion.identity);
                        }

                        enemy_status.Attacked(player_status.Attack);
                    }else if(player_status_gun_man != null)
                    {
                        if (player_status_gun_man.SpecialAttackMode)
                        {
                            Instantiate(ExplosionObject, collision.gameObject.transform.position, Quaternion.identity);
                        }

                        enemy_status.Attacked(player_status_gun_man.Attack);
                    }

                }
            }
            if (collision.CompareTag("Boss"))
            {
                //敵がダメージを受けたとき。
                boss_status_player_similar = collision.gameObject.GetComponent<BossStatusSimilarPlayer>();
                gun_boss_status = collision.gameObject.GetComponent<GunBossStatusScript>();


                if (gun_boss_status != null)
                {
                    //BOSSGUNのスクリプト実行
                    gun_boss_status.Damage = true;
                    //gun_boss_status.gameObject.GetComponent<GunBossMoveScript>().MoveMode = false;
                    if(player_status != null)
                    {
                        if (player_status.SpecialAttackMode)
                        {
                            Instantiate(ExplosionObject, collision.gameObject.transform.position, Quaternion.identity);
                        }
                        gun_boss_status.Attacked(player_status.Attack);
                    }else if(player_status_gun_man != null)
                    {
                        if (player_status_gun_man.SpecialAttackMode)
                        {
                            Instantiate(ExplosionObject, collision.gameObject.transform.position, Quaternion.identity);
                        }
                        gun_boss_status.Attacked(player_status_gun_man.Attack);
                    }

                }
                if (boss_status_player_similar != null)
                {
                    boss_status_player_similar.Damage = true;
                    if(PlayerControllerScript != null)
                    {
                        PlayerControllerScript.AttackColliderMode = true;
                    }else if(PlayerGunManControllerScript != null)
                    {
                        PlayerGunManControllerScript.AttackColliderMode = true;
                    }

                    boss_status_player_similar.gameObject.GetComponent<EnemyBossSimilarPlayerMoveScript>().MoveMode = false;
                    if(player_status != null)
                    {
                        if (player_status.SpecialAttackMode)
                        {
                            Instantiate(ExplosionObject, collision.gameObject.transform.position, Quaternion.identity);
                        }
                        boss_status_player_similar.Attacked(player_status.Attack);
                    }else if(player_status_gun_man != null)
                    {
                        if (player_status_gun_man.SpecialAttackMode)
                        {
                            Instantiate(ExplosionObject, collision.gameObject.transform.position, Quaternion.identity);
                        }
                        boss_status_player_similar.Attacked(player_status_gun_man.Attack);
                    }

                }

            }
        }
        if (mine_status == MineStatus.Boss)
        {
            if (collision.CompareTag("Player"))
            {
                if (EnemyBossSimilarPlayerControllerScript != null)
                {
                    // SimilarBossPlayerの攻撃
                    EnemyBossSimilarPlayerControllerScript.AttackColliderMode = true;
                    PlayerStatus player_status = collision.gameObject.GetComponent<PlayerStatus>();

                    PlayerStatusGunMan player_status_gun_man = collision.gameObject.GetComponent<PlayerStatusGunMan>();
                    
                    if (EnemyBossSimilarPlayerControllerScript.SpecialAttackMode)
                    {
                        Instantiate(ExplosionObject, collision.gameObject.transform.position, Quaternion.identity);
                    }
                    if(player_status != null)
                    {
                        if (!player_status.BlockDefenseHere)
                        {
                            player_status.Attacked(EnemyBossSimilarPlayerControllerScript.gameObject.GetComponent<BossStatusSimilarPlayer>().Attack, boss_status_player_similar.KnockPower);

                        }
                        player_status.BlockDefenseHere = false;
                    }else if(player_status_gun_man != null)
                    {
                        player_status_gun_man.Attacked(EnemyBossSimilarPlayerControllerScript.gameObject.GetComponent<BossStatusSimilarPlayer>().Attack, boss_status_player_similar.KnockPower);
                    }

                }
            }
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {

        if (mine_status == MineStatus.Enemy)
        {

            if (EnemyObject != null && Attackto_or == AttackToOr.Player)
            {
                if (collision.gameObject.CompareTag("Player"))
                {
                    enemy_status = EnemyObject.GetComponent<EnemyStatus>();

                    //Enemyの攻撃
                    PlayerStatus player_status = collision.gameObject.GetComponent<PlayerStatus>();
                    PlayerStatusGunMan player_status_gun_man = collision.gameObject.GetComponent<PlayerStatusGunMan>();
                    if(player_status != null)
                    {
                        if (!player_status.BlockDefenseHere)
                        {
                            player_status.Attacked(enemy_status.Attack, Vector2.zero);
                        }
                        player_status.BlockDefenseHere = false;
                    }else if(player_status_gun_man != null)
                    {
                        player_status_gun_man.Attacked(enemy_status.Attack, Vector2.zero);
                    }

                }
            }
        }

    }

    public void ColliderChange(bool mode)
    {
        if (!mode)
        {
            Destroy(boxCollider);
        }
        else
        {
            boxCollider = this.gameObject.AddComponent<BoxCollider2D>();
            boxCollider.size = ColliderSize;
            boxCollider.offset = ColliderOffSet;
            boxCollider.isTrigger = true;
        }
    }


}
