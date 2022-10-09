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
    public List<string> ComboNames;
    private int ComboNowIndex = 0;
    private int ComboCount = 0;
    public string ComboNameNow;
    
    private List<string> AttackNames = new List<string>();
    private float AttackingTimeNow; //攻撃アニメーションの時間
    private bool AttackEnd = true;
    private string AttackName = "Attack_1";
    private float NextAttackingWaitTimeNow;
    private ComboManagerScript combo_manager_script;
    private void Start()
    {
        anim = this.gameObject.GetComponent<Animator>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        Player = GameObject.FindWithTag("Player");
        combo_manager_script = this.gameObject.GetComponent<ComboManagerScript>();
        foreach (string AttackName in AttackNameWithObjects.Keys)
        {
            AttackNames.Add(AttackName);
        }
        ComboNames = new List<string>(combo_manager_script.ComboNameWithAnimName.Keys);
        ComboNameNow = ComboNames[0];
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
                //ComboNameNow = ComboNames[0];
                anim.SetTrigger(combo_manager_script.ComboNameWithAnimName[ComboNameNow][ComboNowIndex]);
                ComboCount = combo_manager_script.ComboNameWithAnimName[ComboNameNow].Count;
                if(ComboCount - 1 > ComboNowIndex)
                {
                    ComboNowIndex ++;
                }
                else if(ComboCount - 1 <= ComboNowIndex)
                {
                    //コンボ終了時
                    int combo_range = Random.Range(0, ComboNames.Count);
                    ComboNameNow = ComboNames[combo_range];
                    ComboNowIndex = 0;
                }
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
