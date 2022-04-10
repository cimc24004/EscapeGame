using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class SamuraiBossStatus : MonoBehaviour
{
    Animator anim;
    Rigidbody2D rigid;
    public float HP;
    public float Attack;

    public Vector2 KnockPower;

    public GameObject[] AttackColliders;
    public Image HpImageInto;
    public float Defense;
    public bool Damage = false;

    public float DestroyWaitTime;

    // Start is called before the first frame update
    void Start()
    {
        foreach(GameObject AttackCollider in AttackColliders){
            AttackColliderEvent attack_collider_event = AttackCollider.GetComponent<AttackColliderEvent>();
            attack_collider_event.KnockPower = this.KnockPower;
            attack_collider_event.Attack = this.Attack;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(HP < 0){
            Dead();
        }
    }
    void Dead()
    {
        anim.SetTrigger("Death");
        rigid.bodyType = RigidbodyType2D.Static;
        Destroy(this.gameObject, DestroyWaitTime);
        // this.gameObject.GetComponent<BoxCollider2D>().isTrigger = true;
        this.gameObject.tag = "Untagged";

    }
    public void Attacked(float Attacked){
        float Damage = Attacked - Defense;
        HP -= Damage;
        if(HpImageInto != null){
            HpImageInto.fillAmount = HP / 100.0f;
        }
        anim.SetTrigger("Damage");
    }



}
