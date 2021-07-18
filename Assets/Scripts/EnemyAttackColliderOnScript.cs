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
    // Start is called before the first frame update
    void Start()
    {
        enemy_animation_change = this.gameObject.GetComponent<EnemyAnimationChange>();
        Target = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if(Target == null)
        {
            Target = GameObject.FindWithTag("Player");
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
