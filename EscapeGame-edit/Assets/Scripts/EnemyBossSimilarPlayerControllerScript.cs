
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
    float NowTime;


    public GameObject AttackSoundObject;
    public bool collisionAttack;
    public bool SpecialAttackMode;
    public AudioSource GardSound;
    public GameObject GardObject;

    public GameObject Attack1ColliderObject;
    public GameObject Attack2ColliderObject;
    public GameObject Attack3ColliderObject;

    private Toggle Attack1_collider_toggle;
    private Toggle Attack2_collider_toggle;
    private Toggle Attack3_collider_toggle;
    private Toggle GardObject_toggle;

    private BoxCollider2D Attack1Collider;
    private BoxCollider2D Attack2Collider;
    private BoxCollider2D Attack3Collider;

    Animator anim;
    public Color32 Myinitcolor;
    public Color32 SpecialAttackMyColor;
    public bool AttackPermit = false;
    float time_2;
    float time_3;

    float time;
    public bool PermitAll = true;
    public bool BlockPermit = true;
    public bool BlockGo = false;
    public float StopRange = 1.5f;


    GameObject Player;
    PlayerSwordManControllerScript player_controller;
    PlayerGunManControllerScript player_gun_man_controller;

    AttackColliderGetScript attack_collider_get;

    EnemyBossSimilarPlayerMoveScript similar_boss_move_script;


    public float DefenseBlock;

    BossStatus boss_status;

    bool gard_once = false;
    CameraShakeScript camera_shake_script;
    // Start is called before the first frame update
    void Start()
    {
        Attack1_collider_toggle = Attack1ColliderObject.GetComponent<Toggle>();
        Attack2_collider_toggle = Attack2ColliderObject.GetComponent<Toggle>();
        Attack3_collider_toggle = Attack3ColliderObject.GetComponent<Toggle>();
        SoundChangeAttack = AttackSoundObject.GetComponent<SoundChnageAttack>();
        GardObject_toggle = GardObject.GetComponent<Toggle>();
        GardObject_toggle.isOn = false;
        anim = GetComponent<Animator>();
        Attack1_collider_toggle.isOn = false;
        Attack2_collider_toggle.isOn = false;
        Attack3_collider_toggle.isOn = false;
        boss_status = this.gameObject.GetComponent<BossStatus>();
        Player = GameObject.FindWithTag("Player");
        
        camera_shake_script = Camera.main.GetComponent<CameraShakeScript>();

        hit_effect_active_script = this.gameObject.GetComponent<HitEffectActiveScript>();

        player_controller = Player.GetComponent<PlayerSwordManControllerScript>();
        player_gun_man_controller = Player.GetComponent<PlayerGunManControllerScript>();
        similar_boss_move_script = GetComponent<EnemyBossSimilarPlayerMoveScript>();
        attack_collider_get = this.gameObject.GetComponent<AttackColliderGetScript>();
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
        if(Attack1ColliderObject.gameObject.activeSelf || Attack2ColliderObject.activeSelf || Attack3ColliderObject.activeSelf){
            time_3 += Time.deltaTime;
            if(time_3 > 2){
                ResetAttacks();
                time_3 = 0;
            }
        }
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
            if(player_controller != null)
            {
                if (!player_controller.AttackEnd)
                {
                    //�߂����A�������������U�����Ă��Ă�����K�[�h����(Random��)
                    int r = Random.Range(1, 10);
                    if (r == 1)
                    {
                        BlockGo = true;
                    }
                }
            }else if(player_gun_man_controller != null)
            {
                if (!player_gun_man_controller.AttackEnd)
                {
                    //�߂����A�������������U�����Ă��Ă�����K�[�h����(Random��)
                    int r = Random.Range(1, 10);
                    if (r == 1)
                    {
                        BlockGo = true;
                    }
                }
            }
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
        Attack1_collider_toggle.isOn = false;
        Attack2_collider_toggle.isOn = false;
        Attack3_collider_toggle.isOn = false;
    }
    public void AttacksEnd()
    {
        AttackEnd = true;
        Attack1_collider_toggle.isOn = false;
        Attack2_collider_toggle.isOn = false;
        Attack3_collider_toggle.isOn = false;
        //Attack1ColliderObject.transform.parent.gameObject.SetActive(false);
    }

    public void Attack1PlayStart()
    {
        Attack1 = true;
        Attack3End = false;
        Attack1_collider_toggle.isOn = true;
    }
    public void Attack2PlayStart()
    {
        Attack2 = true;
        Attack2_collider_toggle.isOn = true;
    }
    public void Attack3PlayStart()
    {
        Attack3_collider_toggle.isOn = true;
        Attack3 = false;
        Attack1 = false;
        Attack2 = false;
        Attack3End = true;
        NowTime = 0;

    }

    public void AttacksPlayStart()
    {
        AttackEnd = false;
        //Attack1ColliderObject.transform.parent.gameObject.SetActive(true);

    }
    public void AttacksMiddle()
    {
        Debug.Log("-------------------------------------------");
        if (attack_collider_get.AttackColliderMode)
        {
            //���������ꍇ
            SoundChangeAttack.AudioPlay(AttackMode.AttackHit);
            attack_collider_get.AttackColliderMode = false;
        }
        else if (!attack_collider_get.AttackColliderMode)
        {
            //��U��̏ꍇ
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
