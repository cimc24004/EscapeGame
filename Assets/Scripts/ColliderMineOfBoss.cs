using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColliderMineOfBoss : MonoBehaviour
{
    Rigidbody2D rigid;

    bool Enabed;

    EnemyBossSimilarPlayerMoveScript enemy_boss_similar_player_move;
    private void Start()
    {
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        enemy_boss_similar_player_move = this.gameObject.GetComponent<EnemyBossSimilarPlayerMoveScript>();
    }

    private void Update()
    {
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log(collision.gameObject);
        if(collision.gameObject.tag == "WindPower")
        {
            Debug.Log("HelloWorld");
            Debug.Log(enemy_boss_similar_player_move);
            enemy_boss_similar_player_move.enabled = false;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Debug.Log("ó£ÇÍÇΩÅI");
        Debug.Log(collision.gameObject);
        if (collision.gameObject.tag == "WindPower")
        {
            enemy_boss_similar_player_move.enabled = true;
        }
    }

}
