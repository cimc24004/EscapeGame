using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class FriendControllerScript : MonoBehaviour
{
    public bool Attack1,Attack2,Attack3;
    Animator anim;

    Toggle toggle;

    public bool RandomAttack;

    public bool AttackNow;
    // Start is called before the first frame update
    void Start()
    {
        anim = this.gameObject.GetComponent<Animator>();
        toggle = this.gameObject.GetComponent<Toggle>();
    }

    // Update is called once per frame
    void Update()
    {
        if(RandomAttack && !AttackNow){
            int r = Random.Range(0,3);
            Debug.Log("RandomRange: " + r.ToString());
            if(r == 0){
                Attack1 = true;
            }else if(r == 1){
                Attack2 = true;

            }else if(r == 2){
                Attack3 = true;
            }
        }
        if(Attack1){
            anim.SetTrigger("Attack1");
            Attack2 = false;
            Attack3 = false;
            AttackNow = true;
        }else if(Attack2){
            anim.SetTrigger("Attack2");
            Attack1 = false;
            Attack3 = false;
            AttackNow = true;
        }else if(Attack3){
            anim.SetTrigger("Attack3");
            Attack1 = false;
            Attack2 = false;
            AttackNow = true;
        }
    }

    public void AttackGO(){
        Debug.Log("AttackGO");
        toggle.isOn = true;
    }

    public void AttackReset(){
        Debug.Log("AttackReset");
        Attack1 = false;
        Attack2 = false;
        Attack3 = false;
        toggle.isOn = false;
        AttackNow = false;
    }
}
