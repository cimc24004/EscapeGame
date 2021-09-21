using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
public class BossStatus : MonoBehaviour
{
    Animator anim;
    Rigidbody2D rigid;
    public float HP;
    public float Attack;

    public Vector2 KnockPower;

    public Vector2 KnockPowerDefense = new Vector2(0.5f, 0.5f);

    public GameObject[] AttackColliders;
    public Image HpImageInto;
    public float Defense;
    public bool Damage = false;

    public float DestroyWaitTime;

    public string HurtAnimationName = "Hurt";

    public string DeadAnimationName = "Death"; 

    bool once = false;

    public bool AttackedPermit = true;

    public bool AttackedMode;

    public float ChangeAttackedModeTime = 0.8f;

    public UnityEvent unity_events_attacked;

    public static float AttackedPermitTime = 0.5f;


    // Start is called before the first frame update
    void Start()
    {
        foreach(GameObject AttackCollider in AttackColliders){
            AttackColliderEvent attack_collider_event = AttackCollider.GetComponent<AttackColliderEvent>();
            attack_collider_event.KnockPower = this.KnockPower;
            attack_collider_event.Attack = this.Attack;
        }
        anim = this.gameObject.GetComponent<Animator>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if(HP < 0){
            if(!once){
                Dead();
                once = true;
            }
        }
    }
    void Dead()
    {
        anim.SetTrigger(DeadAnimationName);
        rigid.bodyType = RigidbodyType2D.Static;
        Destroy(this.gameObject, DestroyWaitTime);
        // this.gameObject.GetComponent<BoxCollider2D>().isTrigger = true;
        this.gameObject.tag = "Untagged";
    }
    public void Attacked(float Attacked, Vector2 KnockPower){
        if(!AttackedPermit){
            return;
        }
        Vector2 KnockedPower = new Vector2(this.transform.localScale.x * -1 * KnockPower.x - (KnockPower.x * KnockPowerDefense.x), KnockPower.y - (KnockPower.y * KnockPowerDefense.y));

        rigid.velocity = (KnockedPower);
        AttackedMode = true;
        float Damage = Attacked - Defense;
        HP -= Damage;
        if(HpImageInto != null){
            HpImageInto.fillAmount = HP / 100.0f;
        }
        
        
        anim.SetTrigger(HurtAnimationName);
        StartCoroutine(AttackedModeChange(false, ChangeAttackedModeTime));
        unity_events_attacked.Invoke();
        AttackedPermit = false;
        StartCoroutine(AttackedPermitModeChange(true, AttackedPermitTime));
    }

    private IEnumerator AttackedModeChange(bool change, float time){
        yield return new WaitForSeconds(time);
        AttackedMode = change;
    }

    private IEnumerator AttackedPermitModeChange(bool change, float time){
        yield return new WaitForSeconds(time);
        AttackedPermit = change;
    }
}
