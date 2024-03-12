using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
public class EnemyAttackController : MonoBehaviour
{
    private Animator anim;
    private EnemyStatus enemy_status;
    private AttackToTarget attack_to_target;
    public bool LongAttackMode;

    [HideIf("LongAttackMode")]
    public List<string> AttackAnimationNames;
    [ShowIf("LongAttackMode")]
    public string LongAttackAnimationName;
    [ShowIf("LongAttackMode")]
    public float LongAttackSpeed;
    [ShowIf("LongAttackMode")]
    public float LongAttackRange = 5;
    [ShowIf("LongAttackMode")]
    public GameObject LongAttackObjectPrefab;

    public float NextAttackTimeWait = 1;
    public bool AttackEnd = true;
    private int NowIndexOfAnimations = 0;
    private float NextAttackTimeWaitNow = 0;
    private EnemyMove enemy_move;
    private ArrowScript arrow_script;
    private float DistanceToPlayer;
    // Start is called before the first frame update
    void Start()
    {
        anim = this.gameObject.GetComponent<Animator>();
        enemy_move = this.gameObject.GetComponent<EnemyMove>();
        enemy_status = this.gameObject.GetComponent<EnemyStatus>();
        attack_to_target = this.gameObject.GetComponent<AttackToTarget>();
    }

    // Update is called once per frame
    void Update()
    {
        DistanceToPlayer = enemy_move.EnemyToPlayerDistance;
        if (!enemy_status.Death)
        {
            if (!LongAttackMode)
            {
                if (AttackEnd && attack_to_target.attack_collider_check.Collider)
                {
                    NextAttackTimeWaitNow += Time.deltaTime;
                    if (NextAttackTimeWaitNow > NextAttackTimeWait)
                    {
                        anim.SetTrigger(AttackAnimationNames[NowIndexOfAnimations]);
                        NextAttackTimeWaitNow = 0;
                    }
                }
            }
            else if (LongAttackMode && DistanceToPlayer < LongAttackRange)
            {
                //’·‹——£UŒ‚‚Ìê‡
                NextAttackTimeWaitNow += Time.deltaTime;
                if (NextAttackTimeWaitNow > NextAttackTimeWait)
                {
                    anim.SetTrigger(LongAttackAnimationName);
                    NextAttackTimeWaitNow = 0;
                }
            }
        }

    }
    public void LongAttackMiddle()
    {
        GameObject LongAttackObject = Instantiate(LongAttackObjectPrefab, this.transform.position, Quaternion.identity);
        ArrowScript arrow_script = LongAttackObject.GetComponent<ArrowScript>();
        arrow_script.DurationThrow = enemy_move.EnemyToPlayerDirection;
        arrow_script.SpeedSetAndGO(LongAttackSpeed);
    }
    public void AttacksMiddle()
    {
        attack_to_target.Attack(AttackToTarget.Target.Player,enemy_status.AttackPower);
    }
    public void AttackStart()
    {
        AttackEnd = false;
    }
    public void AttacksEnd()
    {
        AttackEnd = true;
        NowIndexOfAnimations += 1;
        if(NowIndexOfAnimations >= AttackAnimationNames.Count)
        {

            NowIndexOfAnimations = 0;
        }
    }
    public void AttacksReset()
    {
        AttackEnd = true;
        NowIndexOfAnimations = 0;
    }
}
