using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

public class AttackToTarget : MonoBehaviour
{
    public enum Target
    {
        Enemy,
        Player
    }
    private GameObject target_object;
    public AttackColliderCheck attack_collider_check;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!attack_collider_check.Collider)
        {
            target_object = null;
        }

    }
    public void Attack(Target _target, float attack)
    {

        if (attack_collider_check.Collider)
        {
            if (_target == Target.Enemy)
            {
                foreach (GameObject target in attack_collider_check.Targets)
                {
                    target_object = target;
                    if (target_object.gameObject.tag == "Enemy")
                    {
                        EnemyStatus enemy_status = target_object.GetComponent<EnemyStatus>();
                        enemy_status.Attacked(attack);
                    }
                    else if (target_object.gameObject.tag == "Boss")
                    {
                        BossStatus boss_status = target_object.GetComponent<BossStatus>();
                        boss_status.Attacked(attack);
                    }
                }


            }
            else if (_target == Target.Player)
            {
                target_object = attack_collider_check.Targets[0];
                PlayerStatus player_status = target_object.GetComponent<PlayerStatus>();
                player_status.Attacked(attack, this.gameObject);
            }
        }
        
    }

}
