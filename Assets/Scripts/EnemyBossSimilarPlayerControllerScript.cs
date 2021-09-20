using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class EnemyBossSimilarPlayerControllerScript : MonoBehaviour
{
    public static EnemyBossSimilarPlayerControllerScript enemy_boss_controller;
    private SoundChnageAttack SoundChangeAttack;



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
    public GameObject GardSoundObject;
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


    GameObject Player;
    PlayerSwordManControllerScript player_controller;
    PlayerGunManControllerScript player_gun_man_controller;

    AttackColliderGetScript attack_collider_get;

    EnemyBossSimilarPlayerMoveScript similar_boss_move_script;

    public float DefenseBlock;

    BossStatus boss_status;

    float initDefense;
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
        initDefense = boss_status.Defense;
        Player = GameObject.FindWithTag("Player");
        
        player_controller = Player.GetComponent<PlayerSwordManControllerScript>();
        player_gun_man_controller = Player.GetComponent<PlayerGunManControllerScript>();
        similar_boss_move_script = GetComponent<EnemyBossSimilarPlayerMoveScript>();
        attack_collider_get = this.gameObject.GetComponent<AttackColliderGetScript>();

        GardObject.SetActive(false);
    }

    private void Awake()
    {
        enemy_boss_controller = this;
    }
    // Update is called once per frame
    void Update()
    {
        if(Attack1ColliderObject.gameObject.activeSelf || Attack2ColliderObject.activeSelf || Attack3ColliderObject.activeSelf){
            time_3 += Time.deltaTime;
            if(time_3 > 1){
                ResetAttacks();
                time_3 = 0;
            }
        }
        if(BlockMode){
            boss_status.Defense = DefenseBlock;
        }else{
            boss_status.Defense = initDefense;
        }
        if(Player == null)
        {
            Player = GameObject.FindWithTag("Player");
        }
        if (Dead)
        {
            AttackPermit = false;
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


        if (Vector2.Distance(this.transform.position, Player.transform.position) < 2)
        {
            //プレイヤーと近い状態
            if(player_controller != null)
            {
                if (!player_controller.AttackEnd)
                {
                    //近いし、もし向こうが攻撃してきていたらガードする(Randomに)
                    int r = Random.Range(1, 5);
                    if (r == 1)
                    {
                        BlockGo = true;
                    }
                }
            }else if(player_gun_man_controller != null)
            {
                if (!player_gun_man_controller.AttackEnd)
                {
                    //近いし、もし向こうが攻撃してきていたらガードする(Randomに)
                    int r = Random.Range(1, 5);
                    if (r == 1)
                    {
                        BlockGo = true;
                    }
                }
            }

            similar_boss_move_script.MoveMode = false;
            AttackGoMode = true;
        }
        else if (Vector2.Distance(this.transform.position, Player.transform.position) > 2)
        {
            //プレイヤーと近くはない状態
            similar_boss_move_script.MoveMode = true;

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
            ResetAttacks();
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

        if (attack_collider_get.AttackColliderMode)
        {
            //当たった場合
            
            SoundChangeAttack.AudioPlay(AttackMode.AttackHit);
            attack_collider_get.AttackColliderMode = false;
        }
        else if (!attack_collider_get.AttackColliderMode)
        {
            //空振りの場合
            SoundChangeAttack.AudioPlay(AttackMode.AttackNone);
        }

    }

    public void BlockGoFalse()
    {
        BlockGo = false;
    }
}
