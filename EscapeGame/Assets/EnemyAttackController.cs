using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackController : MonoBehaviour
{
    private Animator anim;
    private EnemyStatus enemy_status;
    private AttackToTarget attack_to_target;
    public List<string> AttackAnimationNames;
    public float NextAttackTimeWait = 1;
    public bool AttackEnd = true;
    private int NowIndexOfAnimations = 0;
    private float NextAttackTimeWaitNow = 0;
    
    // Start is called before the first frame update
    void Start()
    {
        anim = this.gameObject.GetComponent<Animator>();

        enemy_status = this.gameObject.GetComponent<EnemyStatus>();
        attack_to_target = this.gameObject.GetComponent<AttackToTarget>();
    }

    // Update is called once per frame
    void Update()
    {
        if (AttackEnd)
        {
            NextAttackTimeWaitNow += Time.deltaTime;
            if(NextAttackTimeWaitNow > NextAttackTimeWait)
            {
                anim.SetTrigger(AttackAnimationNames[NowIndexOfAnimations]);
                NextAttackTimeWaitNow = 0;
            }
        }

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
