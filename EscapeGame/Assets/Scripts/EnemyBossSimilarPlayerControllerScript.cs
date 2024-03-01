
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class EnemyBossSimilarPlayerControllerScript : MonoBehaviour
{
    public static EnemyBossSimilarPlayerControllerScript enemy_boss_controller;
    private SoundChnageAttack SoundChangeAttack;

    private HitEffectActiveScript hit_effect_active_script;

    private Rigidbody2D rigid;

    public bool Attack1 = false;
    public bool Attack2 = false;
    public bool Attack3 = false;
    public bool Attack3End = false;
    public bool AttackSoundMode = false;
    public bool SpecialAttackPermit = false;

    public bool AttackEnd = true;


    public bool BlockMode = false;
    public bool AttackGoMode;
    public bool Hurt;
    public bool Dead;


    public GameObject AttackSoundObject;
    public bool collisionAttack;
    public bool SpecialAttackMode;
    public AudioSource GardSound;
    public GameObject GardObject;

    private Toggle GardObject_toggle;
    private AttackToTarget attack_to_target;

    Animator anim;
    public bool AttackPermit = false;
    float time_2;
    float time_3;

    float time;
    public bool PermitAll = true;
    public bool BlockPermit = true;
    public bool BlockGo = false;
    public float StopRange = 1.5f;
    public AttackColliderCheck attack_collider_check;

    GameObject Player;

    EnemyBossSimilarPlayerMoveScript similar_boss_move_script;


    public float DefenseBlock;

    BossStatus boss_status;

    bool gard_once = false;
    CameraShakeScript camera_shake_script;
    private PlayerStatus player_status;
    // Start is called before the first frame update
    void Start()
    {
        SoundChangeAttack = AttackSoundObject.GetComponent<SoundChnageAttack>();
        GardObject_toggle = GardObject.GetComponent<Toggle>();
        GardObject_toggle.isOn = false;
        anim = GetComponent<Animator>();
        boss_status = this.gameObject.GetComponent<BossStatus>();
        Player = GameObject.FindWithTag("Player");
        player_status = Player.GetComponent<PlayerStatus>();
        camera_shake_script = Camera.main.GetComponent<CameraShakeScript>();
        attack_to_target = this.gameObject.GetComponent<AttackToTarget>();
        hit_effect_active_script = this.gameObject.GetComponent<HitEffectActiveScript>();

        similar_boss_move_script = GetComponent<EnemyBossSimilarPlayerMoveScript>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        GardObject.SetActive(false);
    }

    private void Awake()
    {
        enemy_boss_controller = this;
    }
    // Update is called once per frame
    void FixedUpdate()
    {

        if(Player == null)
        {
            Player = GameObject.FindWithTag("Player");
        }
        if (Dead)
        {
            AttackPermit = false;
            BlockPermit = false;
            BlockGo = false;
            AttackGoMode = false;
            PermitAll = false;
            rigid.velocity = Vector2.zero;
            similar_boss_move_script.PermitMove = false;
            similar_boss_move_script.MoveMode = false;
            ResetAttacks();
            return;
        }
        if (!PermitAll)
        {
            return;
        }
        if (similar_boss_move_script.RollMode)
        {
            ResetAttacks();
            return;
        }
        if(Camera.main != null){
            camera_shake_script = Camera.main.GetComponent<CameraShakeScript>();
        }
        if(!boss_status.AttackedMode){
            gard_once = false;
            
        }
        if (Vector2.Distance(this.transform.position, Player.transform.position) < StopRange)
        {
            //�v���C���[�Ƌ߂����
            similar_boss_move_script.PermitMove = false;
            AttackGoMode = true;
        }
        else if (Vector2.Distance(this.transform.position, Player.transform.position) > StopRange)
        {
            //�v���C���[�Ƌ߂��͂Ȃ����
            similar_boss_move_script.PermitMove = true;

            AttackGoMode = false;
            // ResetAttacks();
        }
        if (AttackGoMode && Attack1 == false && Attack2 == false && Attack3 == false && AttackEnd == true && !BlockMode) {
            //anim.SetBool("Attack1", true);
            anim.SetTrigger("Attack1");
        }
        else if (AttackGoMode && Attack2 == false && Attack1 == true && Attack3 == false && AttackEnd == true && !BlockMode)
        {
            //anim.SetBool("Attack2", true);
            anim.SetTrigger("Attack2");


        }
        else if (AttackGoMode && Attack3 == false && Attack1 == true && Attack2 == true && AttackEnd == true && !BlockMode)
        {
            //anim.SetBool("Attack3", true);
            anim.SetTrigger("Attack3");
        }

        else if (BlockPermit && BlockGo)
        {
            BlockMode = true;
            // ResetAttacks();
            anim.SetTrigger("Block");
            anim.SetBool("IdleBlock", true);
            GardObject_toggle.isOn = true;
            Invoke("BlockGoFalse", 1.5f);
        }
        if (!BlockGo)
        {
            BlockMode = false;
            GardObject_toggle.isOn = false;
            anim.SetBool("IdleBlock", false);
        }

    }
    public void ResetAttacks()
    {
        Attack1 = false;
        Attack2 = false;
        Attack3 = false;
        AttackEnd = true;
    }
    public void AttacksEnd()
    {
        AttackEnd = true;
        //Attack1ColliderObject.transform.parent.gameObject.SetActive(false);
    }

    public void Attack1PlayStart()
    {
        Attack1 = true;
        Attack3End = false;
    }
    public void Attack2PlayStart()
    {
        Attack2 = true;
    }
    public void Attack3PlayStart()
    {
        Attack3 = false;
        Attack1 = false;
        Attack2 = false;
        Attack3End = true;
    }

    public void AttacksPlayStart()
    {
        AttackEnd = false;
        //Attack1ColliderObject.transform.parent.gameObject.SetActive(true);

    }
    public void AttacksMiddle()
    {
        if (attack_collider_check.Collider)
        {
            attack_to_target.Attack(AttackToTarget.Target.Player, boss_status.Attack);
            SoundChangeAttack.AudioPlay(AttackMode.AttackHit);
        }else if (!attack_collider_check.Collider)
        {
            SoundChangeAttack.AudioPlay(AttackMode.AttackNone);

        }

    }


    public void BlockEvent(){
        float EnemyToPlayerPlusOrMinus = 0;
        if(similar_boss_move_script.PlayerToEnemy > 0){
            EnemyToPlayerPlusOrMinus = 1;
        }else{
            EnemyToPlayerPlusOrMinus = -1;
        }
        hit_effect_active_script.ActiveGardOn();
        if(BlockMode && EnemyToPlayerPlusOrMinus == this.transform.localScale.x && !gard_once){
            gard_once = true;
            StartCoroutine(camera_shake_script.Shake(0.1f, 0.25f));
            rigid.velocity = new Vector2(this.transform.localScale.x * -50, 0);
            GardSound.PlayOneShot(GardSound.clip);
            boss_status.AttackedPermit = false;
        }else if(!BlockMode && !boss_status.AttackedMode){
            boss_status.AttackedPermit = true;
        }
    }
    public void BlockGoFalse()
    {
        BlockGo = false;
    }
}
