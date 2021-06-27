using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AttackColliderEvent : MonoBehaviour
{
    [SerializeField]
    public enum AttackToPlayerOrEnemy
    {
        Enemy,
        Player
    }
    public AttackToPlayerOrEnemy attackToPlayerOrEnemy;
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
    // Start is called before the first frame update
    void Start()
    {
        boxCollider = this.gameObject.GetComponent<BoxCollider2D>();
        ColliderOffSet = boxCollider.offset;
        ColliderSize = boxCollider.size;
        if(AttackToPlayerOrEnemy.Enemy == attackToPlayerOrEnemy)
        {
            PlayerControllerScript = GameObject.FindWithTag("Player").GetComponent<PlayerControllerScript>();
            this.gameObject.SetActive(false);
            player_status = GameObject.FindWithTag("Player").GetComponent<PlayerStatus>();
        }else if(AttackToPlayerOrEnemy.Player == attackToPlayerOrEnemy)
        {
            EnemyBossSimilarPlayerControllerScript = EnemyBossSimilarPlayerControllerScript.enemy_boss_controller;
            boss_status_player_similar = EnemyBossSimilarPlayerControllerScript.enemy_boss_controller.gameObject.GetComponent<BossStatusSimilarPlayer>();
            gun_boss_status = GunBossStatusScript.gun_boss_status;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter2D(Collider2D collision)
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


            if(gun_boss_status != null)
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
            if(boss_status_player_similar != null)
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
        if (collision.CompareTag("Player"))
        {
            if(EnemyBossSimilarPlayerControllerScript != null)
            {
                // SimilarBossPlayerの攻撃
                EnemyBossSimilarPlayerControllerScript.AttackColliderMode = true;
                PlayerStatus player_status = collision.gameObject.GetComponent<PlayerStatus>();
                if (EnemyBossSimilarPlayerControllerScript.SpecialAttackMode)
                {
                    Instantiate(ExplosionObject, collision.gameObject.transform.position, Quaternion.identity);
                }
                Debug.Log("AttackedされたしでもBlockDefenseHereはー０－ーーーー" + player_status.BlockDefenseHere);
                if (!player_status.BlockDefenseHere)
                {
                    player_status.Attacked(EnemyBossSimilarPlayerControllerScript.gameObject.GetComponent<BossStatusSimilarPlayer>().Attack, boss_status_player_similar.KnockPower);
                }
                player_status.BlockDefenseHere = false;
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
