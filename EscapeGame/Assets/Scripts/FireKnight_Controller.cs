using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
public class FireKnight_Controller : SerializedMonoBehaviour
{
    private Animator anim;
    private Rigidbody2D rigid;
    private BossStatus boss_status;
    private GameObject Player;
    public Dictionary<string, GameObject> AttackNameWithObjects = new Dictionary<string, GameObject>();
    public List<string> ComboNames;
    private int ComboNowIndex = 0;
    private int ComboCount = 0;
    public string ComboNameNow;
    public bool NextAttackColliderHideMeasureMode;
    private List<string> AttackNames = new List<string>();
    private float AttackingTimeNow; //攻撃アニメーションの時間
    private bool AttackEnd = true;
    private string AttackName = "Attack_1";
    private float NextAttackingWaitTimeNow;
    private string AttackNameFromComboLists = "";
    private ComboManagerScript combo_manager_script;
    private float NextAttackColliderHideTimeNow;
    private FireKnight_Move fireknight_move;
    private void Start()
    {
        anim = this.gameObject.GetComponent<Animator>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        fireknight_move = this.gameObject.GetComponent<FireKnight_Move>();
        Player = GameObject.FindWithTag("Player");
        boss_status = this.gameObject.GetComponent<BossStatus>();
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
        if (NextAttackColliderHideMeasureMode)
        {
            NextAttackColliderHideTimeNow += Time.deltaTime;
            if (NextAttackColliderHideTimeNow > AnimatorPlus.GetAnimationClipLength(anim, AttackNameFromComboLists))
            {
                
                NextAttackColliderHideTimeNow = 0;
                NextAttackColliderHideMeasureMode = false;
            }
            if(NextAttackColliderHideTimeNow > AnimatorPlus.GetAnimationClipLength(anim, AttackNameFromComboLists) - 0.5f)
            {
                AttackCollidersHide();
            }
        }
        if (boss_status.Death)
        {
            AttackReset();
            return;
        }

        if (!AttackEnd)
        {
            AttackingTimeNow += Time.deltaTime;
            
            if (AttackingTimeNow > AnimatorPlus.GetAnimationClipLength(anim, AttackName))
            {
                AttackEnd = true;
                fireknight_move.MomentMoveMode = true;
                NextAttackingWaitTimeNow = 0;
                AttackingTimeNow = 0;
            }
            else
            {
                fireknight_move.MomentMoveMode = false;
            }
        }
        if (AttackEnd)
        {
            NextAttackingWaitTimeNow += Time.deltaTime;
            if (NextAttackingWaitTimeNow > 1)
            {
                //ComboNameNow = ComboNames[0];
                AttackNameFromComboLists = combo_manager_script.ComboNameWithAnimName[ComboNameNow][ComboNowIndex];
                anim.SetTrigger(AttackNameFromComboLists);
                ComboCount = combo_manager_script.ComboNameWithAnimName[ComboNameNow].Count;
                if (ComboCount - 1 > ComboNowIndex)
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
        NextAttackColliderHideMeasureMode = true;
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
