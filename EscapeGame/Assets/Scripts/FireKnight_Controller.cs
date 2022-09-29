using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
public class FireKnight_Controller : SerializedMonoBehaviour
{
    private Animator anim;
    private Rigidbody2D rigid;
    private GameObject Player;
    public Dictionary<string, GameObject> AttackNameWithObjects = new Dictionary<string, GameObject>();
    private List<string> AttackNames = new List<string>();
    private float AttackingTimeNow; //攻撃アニメーションの時間
    private bool AttackEnd = true;
    private string AttackName = "Attack_1";
    private float NextAttackingWaitTimeNow;
    private void Start()
    {
        anim = this.gameObject.GetComponent<Animator>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        Player = GameObject.FindWithTag("Player");
        foreach(string AttackName in AttackNameWithObjects.Keys)
        {
            AttackNames.Add(AttackName);
        }
    }

    private void Update()
    {
        if (!AttackEnd)
        {
            AttackingTimeNow += Time.deltaTime;

            if (AttackingTimeNow > AnimatorPlus.GetAnimationClipLength(anim, AttackName))
            {
                AttackEnd = true;
                NextAttackingWaitTimeNow = 0;
                AttackingTimeNow = 0;
            }
        }
        if (AttackEnd)
        {
            NextAttackingWaitTimeNow += Time.deltaTime;
            if (NextAttackingWaitTimeNow > 1)
            {
                anim.SetTrigger(AttackNames[Random.Range(0, AttackNames.Count)]);
            }
        }
    }

    public void AttackOnAnimationStart(string _attack_name)
    {
        AttackName = _attack_name;
        AttackEnd = false;
    }
    public void Attack()
    {
        AttackNameWithObjects[this.AttackName].SetActive(true);

    }
    public void AttackCollidersHide()
    {
        foreach (GameObject AttackObject in AttackNameWithObjects.Values)
        {
            AttackObject.SetActive(false);
        }
    }
    public void AttackReset()
    {
        AttackCollidersHide();
    }
}
