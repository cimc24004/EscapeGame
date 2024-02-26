using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class EnemyController : MonoBehaviour
{
    private CharactorMovePermit charactor_move_permit;
    private EnemyAttackController enemy_attack_controller;
    private EnemyMove enemy_move;
    // Start is called before the first frame update
    void Start()
    {
        charactor_move_permit = this.gameObject.GetComponent<CharactorMovePermit>();
        enemy_move = this.gameObject.GetComponent<EnemyMove>();
        enemy_attack_controller = this.gameObject.GetComponent<EnemyAttackController>();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
