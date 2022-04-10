using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FriendStatus : MonoBehaviour
{
    public GameObject[] AttackColliders;
    public float HP;
    public float Attack;

    public float Defense;

    bool Dead;

    Animator animator;

    public Vector2 KnockPower;
    // Start is called before the first frame update
    void Start()
    {
        animator = this.gameObject.GetComponent<Animator>();
        foreach(GameObject AttackCollider in AttackColliders){
            AttackColliderEvent attack_collider_event = AttackCollider.GetComponent<AttackColliderEvent>();
            attack_collider_event.Attack = Attack;
            attack_collider_event.KnockPower = KnockPower;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Dead){
            animator.SetTrigger("Dead");
        }
    }

    public void Attacked(float Attacked, Vector2 KnockPower){
        //攻撃されたときの関数
        float Damage = Attacked - this.Defense;

        if(Damage > 0){
            HP -= Damage;
        }

    }
}
