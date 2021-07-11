using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAnimationChange : MonoBehaviour
{
    public enum AnimationStatus {
        Walk,
        Attack,
        Stop
    }
    public AnimationStatus anim_status;
    Animator anim;
    public GameObject AttackCollider;
    // Start is called before the first frame update
    void Start()
    {
        anim = this.gameObject.GetComponent<Animator>();
        AttackCollider.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(anim_status != AnimationStatus.Attack)
        {
            AttackCollider.SetActive(false);
        }
        if (anim_status == AnimationStatus.Attack)
        {
            anim.SetTrigger("Attack");
            AttackCollider.SetActive(true);
        }
        else if(anim_status == AnimationStatus.Walk)
        {
            anim.SetTrigger("Walk");

        }
        else if(anim_status == AnimationStatus.Stop)
        {

        }
    }
}
