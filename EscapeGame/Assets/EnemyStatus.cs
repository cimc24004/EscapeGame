using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class EnemyStatus : MonoBehaviour
{
    private Animator anim;
    private CharactorMovePermit charactor_move_permit;
    public float Defense = 0;
    public bool Death;
    public float HP = 100;
    public float AttackPower = 1;
    public float DestroyWaitAfterDeath = 1;
    public UnityEvent AttackedEvent;
    private EnemyAttackController enemy_attack_controller;
    // Start is called before the first frame update
    void Start()
    {
        anim = this.gameObject.GetComponent<Animator>();
        charactor_move_permit = this.gameObject.GetComponent<CharactorMovePermit>();
        enemy_attack_controller = this.gameObject.GetComponent<EnemyAttackController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Death)
        {
            charactor_move_permit.StopGO();
        }
    }
    public void Attacked(float attacked)
    {
        AttackedEvent.Invoke();
        enemy_attack_controller.AttacksReset();
        float Damage = attacked - Defense;
        HP -= Damage;
        anim.SetTrigger("Hurt");
        if(HP <= 0)
        {
            Death = true;
        }
    }
    public void Deaded()
    {
        Destroy(this.gameObject, DestroyWaitAfterDeath);
    }
}
