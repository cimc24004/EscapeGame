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
    PlayerControllerScript PlayerControllerScript;
    EnemyBossSimilarPlayerControllerScript EnemyBossSimilarPlayerControllerScript;
    PlayerStatus player_status;
    EnemyStatus enemy_status;
    BossStatusSimilarPlayer boss_status_player_similar;
    GunBossStatusScript gun_boss_status;

    public GameObject ExplosionObject;
    public GameObject EnemyObject;
    // Start is called before the first frame update
    void Start()
    {
        boxCollider = this.gameObject.GetComponent<BoxCollider2D>();
        ColliderOffSet = boxCollider.offset;
        ColliderSize = boxCollider.size;
        PlayerControllerScript = GameObject.FindWithTag("Player").GetComponent<PlayerControllerScript>();
        if (AttackToOr.Boss == Attackto_or || AttackToOr.Enemy == Attackto_or)
        {
            if(mine_status == MineStatus.Player)
            {
                this.gameObject.SetActive(false);
                player_status = GameObject.FindWithTag("Player").GetComponent<PlayerStatus>();
            }
        }else if(AttackToOr.Player == Attackto_or)
        {
            if(mine_status == MineStatus.Boss)
            {
                Debug.Log(this.transform.parent.parent.gameObject.name);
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
                    PlayerControllerScript.AttackColliderMode = true;
                    enemy_status.Damage = true;
                    collision.gameObject.GetComponent<AudioSource>().Play();
                    collision.gameObject.GetComponent<ChaseToPlayer>().WalkMode = false;
                    if (player_status.SpecialAttackMode)
                    {
                        Instantiate(ExplosionObject, collision.gameObject.transform.position, Quaternion.identity);
                    }
                    enemy_status.Attacked(player_status.Attack);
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
                    if (player_status.SpecialAttackMode)
                    {
                        Instantiate(ExplosionObject, collision.gameObject.transform.position, Quaternion.identity);
                    }
                    gun_boss_status.Attacked(player_status.Attack);
                }
                if (boss_status_player_similar != null)
                {
                    boss_status_player_similar.Damage = true;
                    PlayerControllerScript.AttackColliderMode = true;

                    boss_status_player_similar.gameObject.GetComponent<EnemyBossSimilarPlayerMoveScript>().MoveMode = false;
                    if (player_status.SpecialAttackMode)
                    {
                        Instantiate(ExplosionObject, collision.gameObject.transform.position, Quaternion.identity);
                    }
                    boss_status_player_similar.Attacked(player_status.Attack);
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
                    if (EnemyBossSimilarPlayerControllerScript.SpecialAttackMode)
                    {
                        Instantiate(ExplosionObject, collision.gameObject.transform.position, Quaternion.identity);
                    }
                    if (!player_status.BlockDefenseHere)
                    {
                        player_status.Attacked(EnemyBossSimilarPlayerControllerScript.gameObject.GetComponent<BossStatusSimilarPlayer>().Attack, boss_status_player_similar.KnockPower);

                    }
                    player_status.BlockDefenseHere = false;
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
                    if (!player_status.BlockDefenseHere)
                    {
                        player_status.Attacked(enemy_status.Attack, Vector2.zero);
                    }
                    player_status.BlockDefenseHere = false;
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

   IEnumerator AttackedTime(float time, EnemyStatus enemy_status, PlayerStatus player_status)
    {
        yield return new WaitForSeconds(time);
        player_status.Attacked(enemy_status.Attack, new Vector2(0, 0));
    }
}
