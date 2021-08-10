using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackColliderOnScript : MonoBehaviour
{
    EnemyAnimationChange enemy_animation_change;
    public float OnColliderRange;
    public float OnMoveRange;
    public float LessStop;
    GameObject Target;

    EnemyStatus enemy_status;

    ChaseToPlayer chase_to_player;
    // Start is called before the first frame update
    void Start()
    {
        enemy_animation_change = this.gameObject.GetComponent<EnemyAnimationChange>();
        Target = GameObject.FindWithTag("Player");
        enemy_status = this.gameObject.GetComponent<EnemyStatus>();
        chase_to_player = this.gameObject.GetComponent<ChaseToPlayer>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Target == null)
        {
            Target = GameObject.FindWithTag("Player");
        }
        if(enemy_status.Dead){
            enemy_animation_change.anim_status = EnemyAnimationChange.AnimationStatus.Death;
            return;
        }
        if (Vector2.Distance(Target.transform.position, this.transform.position) <= OnColliderRange)
        {
            enemy_animation_change.anim_status = EnemyAnimationChange.AnimationStatus.Attack;
        }
        else if(Vector2.Distance(Target.transform.position, this.transform.position) <= OnMoveRange)
        {
            enemy_animation_change.anim_status = EnemyAnimationChange.AnimationStatus.Walk;
        }
        else if(Vector2.Distance(Target.transform.position, this.transform.position) >= LessStop)
        {
            enemy_animation_change.anim_status = EnemyAnimationChange.AnimationStatus.Stop;
        }

    }
}
