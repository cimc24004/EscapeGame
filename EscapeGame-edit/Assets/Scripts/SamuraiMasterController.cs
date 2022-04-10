using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using DG.Tweening;
public class SamuraiMasterController : SerializedMonoBehaviour
{
    [Range(0, 100)]
    public int StoreGORandom;
    public List<string> AttackList = new List<string>();
    public Dictionary<string, GameObject> AttackObjectList;
    public GameObject AttackStoreCollider;
    public GameObject AttackDownCollider;
    public AudioSource AttackSound;
    private SamuraiMasterMove samurai_move_master;
    private string AttackNowName;
    private float AttackTeleportingObjectCreateTimeNow;
    public float ToPlayerSpeed = 8f;
    public float TeleportSpeed = 7f;
    private int AttackListIndex = 0;
    private int AttackListBeforeIndex = -1;
    public GameObject TeleportPrefab;
    public float AttackRange;
    private bool AttackEnd;
    private float AttackWhileTime = 0;
    private float AttackWhileTimeNow = 0;
    [HideInInspector]
    public float ToPlayerDistance;
    public bool AttackStoreMode = false;
    public AudioSource StoreUpSound;
    public AudioSource StoreReadySound;
    public float AttackStoreWaitTime;
    public Animator AttackDownUpAnim;
    [HideInInspector]
    public int ToPlayerDirection = 1;
    private float AttackStoreWaitTimeNow = 0f;
    private Animator anim;
    private Rigidbody2D rigid;
    private GameObject Player;
    public float AttackNextTime = 0.3f;
    private float AttackNextTimeDefault => AttackNextTime;
    public bool PermitAttackNormal = true;
    private float StoreUpTimeNow = 0;
    private bool StoreUpMode = false;
    private bool StoreUpOnce = false;
    private float RandomStoreMeasureTimeNow = 0;
    public bool TeleportToPlayer = false;
    private float AttackStoreTimeFromStartNow = 0;
    private bool StoreAttackStart;
    private bool TeleportToPlayerOnce = false;
    private bool AttackStoreModeOnce = false;
    public bool jump = false;
    public GroundCheckScript ground_check_script;
    public float JumpPower = 5;
    public bool JumpAttackNow = false;
    public bool JumpNow = false;
    public bool AttackStorePermit = true;
    private Tween jump_tween;
    private float AttackDownUpMeasureTimeNow = 0;
    public bool AttackDownMeasureMode = false;
    public bool StoreAttacking;
    // Start is called before the first frame update
    void Start()
    {
        anim = this.gameObject.GetComponent<Animator>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        samurai_move_master = this.gameObject.GetComponent<SamuraiMasterMove>();
        Player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        anim.SetBool("Grounded", ground_check_script.Ground);
        ToPlayerDistance = Vector2.Distance(this.transform.position, Player.transform.position);
        if(Player.transform.position.x - this.transform.position.x > 0){
            ToPlayerDirection = 1;
        }else if(Player.transform.position.x - this.transform.position.x < 0){
            ToPlayerDirection = -1;
        }
        if(AttackListBeforeIndex >= 0){
            AttackObjectList[AttackList[AttackListBeforeIndex]].gameObject.SetActive(false);
        }
        if(StoreAttackStart){
            AttackStoreTimeFromStartNow += Time.deltaTime;
            if(AttackStoreTimeFromStartNow > AnimatorPlus.GetAnimationClipLength(anim, "Attack2StoreUp")){
                PermitAttackNormal = true;
                StoreAttackStart = false;
                AttackStoreTimeFromStartNow = 0;
            }
        }
        if(Mathf.Abs(Player.transform.position.x - this.transform.position.x) >= 3)
        {
            if (ground_check_script.Ground && !AttackStoreMode)
            {
                int RandomGet = Random.Range(0, 100);
                if(RandomGet == 1)
                {
                    jump = true;
                }
            }
        }   
        if (AttackStorePermit)
        {
            RandomStoreMeasureTimeNow += Time.deltaTime;
            if (RandomStoreMeasureTimeNow > 1)
            {
                int RandomGet = Random.Range(0, StoreGORandom);
                if (RandomGet == StoreGORandom - 1)
                {
                    if (!TeleportToPlayer && !StoreUpMode && !AttackStoreMode)
                    {
                        AttackStoreMode = true;
                    }
                }

                RandomStoreMeasureTimeNow = 0;
            }
        }
        else
        {
            TeleportToPlayer = false;
            StoreUpMode = false;
            AttackStoreMode = false;
        }



        if (AttackStorePermit)
        {
            if (StoreUpMode)
            {
                StoreUpTimeNow += Time.deltaTime;
                AttackStoreTimeFromStartNow += Time.deltaTime;

                if (StoreUpTimeNow > 2f)
                {
                    StoreAttacking = false;
                    samurai_move_master.PermitMove = true;
                    StoreUpTimeNow = 0;
                    TeleportToPlayer = true;
                    StoreUpMode = false;
                }
            }
        }
        if(TeleportToPlayer){
            Teleporting();
            TeleportToPlayerOnce = false;
        }else{
            if(!TeleportToPlayerOnce){
                AttacksReset();
                TeleportToPlayerOnce = true;
            }
            anim.SetBool("Teleport", false);
        }
        if (AttackStorePermit)
        {
            if (AttackStoreMode && !StoreAttackStart && !jump)
            {
                StoreUpOnce = false;
                AttackStoreWaitTimeNow += Time.deltaTime;
                StoreAttacking = true;
                if (AttackStoreWaitTimeNow > AttackStoreWaitTime)
                {
                    anim.SetBool("AttackStore", false);
                    StoreAttacking = true;
                    anim.SetTrigger("AttackStoreUp");
                    rigid.velocity = new Vector2(ToPlayerDirection * ToPlayerSpeed, rigid.velocity.y);
                    AttackStoreMode = false;
                    StoreUpMode = true;
                    AttackStoreWaitTimeNow = 0;
                }
                else
                {
                    anim.SetBool("AttackStore", true);
                    samurai_move_master.PermitMove = false;
                    PermitAttackNormal = false;
                }
            }
            else
            {
                AttackStoreModeOnce = false;
                AttackStoreWaitTimeNow = 0;
            }
        }

        if(PermitAttackNormal && !StoreAttackStart){
            if(ToPlayerDistance < AttackRange){
                if(AttackWhileTimeNow > AttackWhileTime + AttackNextTime){
                    anim.SetTrigger(AttackList[AttackListIndex]);

                    AttackListBeforeIndex = AttackListIndex;
                    AttackListIndex += 1;
                    if(AttackListIndex >= AttackList.Count){
                        AttackListIndex = 0;
                    }

                    AttackWhileTimeNow = 0;
                }else{
                    AttackWhileTimeNow += Time.deltaTime;
                }
            }else{
                AttacksReset();
            }
        }else{
            AttacksReset();
        }
        if (jump && !JumpNow && !JumpAttackNow && !StoreAttacking && !StoreUpMode)
        {
            Jump();
            jump = false;
        }
        if (JumpNow && !StoreAttacking)
        {
            if (Mathf.Abs(this.transform.position.x - Player.transform.position.x) <= 2)
            {
                JumpAttack();
            }
        }
        else
        {
            AttackDownCollider.SetActive(false);
            anim.SetBool("AttackDown", false);
        }
        if (JumpAttackNow)
        {
            if (ground_check_script.Ground)
            {
                AttackDownCollider.SetActive(false);
                anim.SetBool("AttackDown", false);
                AttackStorePermit = true;
                AttackStoreMode = false;
                AttackDownUpAnim.gameObject.SetActive(true);
                AttackDownUpAnim.Play("AttackStoreUp", 0);
                JumpNow = false;
                JumpAttackNow = false;
                AttackDownMeasureMode = true;
                jump_tween.Kill();
            }
        }
        if (JumpNow)
        {
            if (ground_check_script.Ground)
            {
                samurai_move_master.PermitMove = true;
            }
        }
        if (JumpAttackNow)
        {
            TeleportToPlayer = false;
            AttackStorePermit = true;
        }
        if (AttackDownMeasureMode)
        {
            AttackDownUpMeasureTimeNow += Time.deltaTime;
            if(AttackDownUpMeasureTimeNow > AnimatorPlus.GetAnimationClipLength(AttackDownUpAnim, "AttackStoreUp"))
            {
                StoreUpSound.Play();
                AttackDownUpAnim.gameObject.SetActive(false);
                AttackDownMeasureMode = false;
                AttackDownUpMeasureTimeNow = 0;
            }
        }
    }
    public void AttackGO(){
        AttackSound.Play();
        AttackObjectList[AttackList[AttackListIndex]].gameObject.SetActive(true);
    }
    private void Jump()
    {
        anim.SetTrigger("Jump");
        JumpNow = true;
        samurai_move_master.PermitMove = false;
        jump_tween = rigid.DOJump(Player.transform.position, JumpPower, 0, 2).SetEase(Ease.Linear).SetLink(this.gameObject).OnComplete(() => {
            JumpNow = false;
        });
    }
    private void JumpAttack()
    {
        //StoreUpTimeNow = 0;
        //StoreAttackStart = false;

        if (!ground_check_script.Ground)
        {
            rigid.velocity = Vector2.down * 5;
            AttackDownCollider.SetActive(true);
            anim.SetBool("AttackDown", true);
            AttackStorePermit = false;
            JumpAttackNow = true;
            jump_tween.Kill();
        }
        else if (ground_check_script.Ground)
        {

        }

    }
    public void AttacksReset(){
        foreach(GameObject AttackCollider in AttackObjectList.Values){
            AttackCollider.SetActive(false);
        }
        AttackStoreCollider.SetActive(false);
        AttackDownCollider.SetActive(false);

        // PermitAttackNormal = true;
        AttackListIndex = 0;
        AttackListBeforeIndex = -1;
    }
    public void AttackStoreUP(){
        anim.Play("AttackStoreUp", 0);
        StoreUpSound.Play();
        AttackStoreCollider.SetActive(true);
    }
    public void AttackStoreUpFromAwake(){
        AttackStoreCollider.SetActive(false);
    }
    public void AttackStoreUpStart(){

        StoreAttackStart = true;
    }
    public void AttackStoreReadyStart(){
        if(!AttackStoreModeOnce){
            StoreReadySound.Play();
            AttackStoreModeOnce = true;
        }
    }
    private void Teleporting(){
        samurai_move_master.Speed = TeleportSpeed;
        anim.SetBool("Teleport", true);
        AttackTeleportingObjectCreateTimeNow += Time.deltaTime;
        if(AttackTeleportingObjectCreateTimeNow > 0.2f){
            Transform TeleportTransform =  Instantiate(TeleportPrefab, this.transform.position, Quaternion.identity).transform;
            TeleportTransform.transform.localScale = new Vector2(this.gameObject.transform.localScale.x, this.gameObject.transform.localScale.y);

            AttackTeleportingObjectCreateTimeNow = 0f;
        }
        if(Vector2.Distance(this.transform.position, Player.transform.position) <= samurai_move_master.StopDistance){
            samurai_move_master.Speed = samurai_move_master.DefaultSpeed;
            AttackTeleportingObjectCreateTimeNow = 0;
            TeleportToPlayer = false;
        }
    }
    [Button]
    public void TeleportStart(){
        TeleportToPlayer = true;
    }
    public void ControlReset()
    {
        JumpAttackNow = false;
        AttackStoreMode = false;
        TeleportToPlayer = false;
        JumpNow = false;

    }
}
