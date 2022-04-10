using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
public class KingBossStatusScript : MonoBehaviour
{
    Animator anim;
    Rigidbody2D rigid;

    KingBossMoveScript enemy_boss_move;
    KingBossControllerScript enemy_boss_controller;
    AudioPlayScript audio_play_script;

    BossStatus boss_status;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        rigid = GetComponent<Rigidbody2D>();
        enemy_boss_move = this.gameObject.GetComponent<KingBossMoveScript>();
        enemy_boss_controller = this.gameObject.GetComponent<KingBossControllerScript>();
        boss_status = this.gameObject.GetComponent<BossStatus>();
        // GameController = GameObject.FindWithTag("GameController");
        // game_controller_script = GameController.GetComponent<GameControllerScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if(boss_status.AttackedMode){
            Debug.Log("------------------BOSSSTAUTS");
            if(enemy_boss_controller.LightingGO){
                enemy_boss_controller.LightingReset();
            }
            int random = Random.Range(0, 3);
            enemy_boss_controller.ResetAttacks();
            if(random == 0){
                enemy_boss_move.Teleport = true;
            }
        }


    }
}
