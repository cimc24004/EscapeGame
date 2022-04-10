using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerGunManControllerScript : MonoBehaviour
{
    public enum PlayerAttackMode
    {
        GunFire,
        StrikeAndKick
    }

    public enum PlayerWeaponMode
    {
        GunHold,
        None
    }


    public PlayerAttackMode player_attack_mode;
    public PlayerWeaponMode player_weapon_mode;
    public bool Attack1;
    public bool Attack2;
    public bool AttackEnd = true;
    public bool Attack2End;
    Animator anim;
    public float AttackStartCanTime;

    public GameObject GunBulletGoPositionSetObject;
    GameObject AttackSoundObject;


    GameObject GameController;

    GameControllerScript game_controller_script;

    public bool AttackColliderMode = false;
    public bool AttackSoundMode = false;

    public KeyCode AttackKey;
    public KeyCode ChangeWeaponKey;
    public KeyCode SpecialAttackKey;
    private SoundChnageAttack SoundChangeAttack;
    float NowTime = 0;

    public bool collisionAttack;

    [Header("�U���R���C�_�[�ꗗ")]
    public GameObject Attack1ColliderObject;
    public GameObject Attack2ColliderObject;

    private Toggle Attack1_collider_toggle;
    private Toggle Attack2_collider_toggle;
    private BoxCollider2D Attack1Collider;

    public GameObject enemy;
    public GameObject GunBulletPrefab;

    PlayerStatusGunMan player_status;

    public bool Hurt;
    public bool Dead;
    public bool AttackPermit = true;
    public bool PermitAll = true;


    public Color32 Myinitcolor;
    public Color32 SpecialAttackMyColor;

    PlayerGunManMoveScript player_move_script;
    
    public float time = 0;
    public float time_2 = 0;

    public float time_fire_permit;

    public bool GunHold;
    public bool StrikeAndKick;

    public float GunFireSpeed;

    public bool GunFirePermit;

    public float GunBulletCreateTime;

    public bool GunBulletTimeMeasureMode;

    public AudioSource gun_source;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        Attack1_collider_toggle = Attack1ColliderObject.GetComponent<Toggle>();
        Attack2_collider_toggle = Attack2ColliderObject.GetComponent<Toggle>();
        GameController = GameObject.FindWithTag("GameController");
        game_controller_script = GameController.GetComponent<GameControllerScript>();
        AttackSoundObject = game_controller_script.AttackSoundObject;
        SoundChangeAttack = AttackSoundObject.GetComponent<SoundChnageAttack>();
        Myinitcolor = this.gameObject.GetComponent<SpriteRenderer>().color;
        player_move_script = this.gameObject.GetComponent<PlayerGunManMoveScript>();
        player_status = this.gameObject.GetComponent<PlayerStatusGunMan>();

        Attack1_collider_toggle.isOn = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (!PermitAll)
        {
            return;
        }
        if (!player_status.SpecialAttackMode && !player_status.SpecialAttackPermit && player_status.ImageSpecialInto.fillAmount != 1)
        {
            //�o�����[�h����Ȃ��Ƃ��A���₵�Ă��� �}�b�N�X�ɂȂ�������s�ł���
            time += Time.deltaTime;
            if (time > player_status.SpecialAttackIncreaseTime)
            {
                player_status.SliderAttackSpecialSet(player_status.SpecialAttackIncreaseTimeForIncreaseGeji);
                time = 0;
            }
        }
        if(GunBulletTimeMeasureMode == true)
        {
            time_fire_permit += Time.deltaTime;
            if(time_fire_permit > GunBulletCreateTime)
            {
                GunFirePermit = true;
                GunBulletTimeMeasureMode = false;
            }
            else
            {
                GunFirePermit = false;
            }
        }
        else
        {
            time_fire_permit = 0;
        }

        if (player_status.SpecialAttackMode && !player_status.SpecialAttackPermit)
        {
            //�o�����[�h�̎��ɔ���������B
            time_2 += Time.deltaTime;
            if(time_2 > player_status.SpecialAttackDecreaseTime)
            {
                // player_status.SliderAttackDownSpecialSet(player_status.SpecialAttackDecreaseTimeForDecreaseGeji);
                time_2 = 0;
            }
        }
        if (player_weapon_mode == PlayerWeaponMode.GunHold)
        {
            GunHold = true;
        }
        else if(player_weapon_mode == PlayerWeaponMode.None)
        {
            GunHold = false;
        }
        if (Input.GetKeyDown(ChangeWeaponKey) && !player_move_script.RollMode)
        {
            if (player_weapon_mode == PlayerWeaponMode.None)
            {
                player_weapon_mode = PlayerWeaponMode.GunHold;
            }
            else if (player_weapon_mode == PlayerWeaponMode.GunHold)
            {
                player_weapon_mode = PlayerWeaponMode.None;
            }
        }

        if (Input.GetKeyDown(AttackKey) && AttackEnd && !player_move_script.RollMode)
        {
            if(PlayerWeaponMode.GunHold == player_weapon_mode)
            {
                player_attack_mode = PlayerAttackMode.GunFire;
            }else if(PlayerWeaponMode.None == player_weapon_mode)
            {
                player_attack_mode = PlayerAttackMode.StrikeAndKick;
            }
            if (PlayerAttackMode.StrikeAndKick == player_attack_mode)
            {
                if (!Attack1 && !Attack2)
                {
                    anim.SetTrigger("Strike");
                }else if (Attack1 && !Attack2)
                {
                    anim.SetTrigger("Kick");
                }
                // ������AnimationEvent�𑖂点�A��� anim.SetBool....
            } else if (PlayerAttackMode.GunFire == player_attack_mode)
            {
                //�e�𗐎˂���
                if (GunFirePermit)
                {
                    anim.SetTrigger("GunFire");
                    Attack1_collider_toggle.isOn = false;
                    ResetAttacks();
                    GunFireAttack();
                    GunFirePermit = false;
                    GunBulletTimeMeasureMode = true;

                }

            }
        }

        anim.SetBool("GunHold", GunHold);
        if (player_move_script.RollMode)
        {
            ResetAttacks();
            return;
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
        if (Input.GetKeyDown(SpecialAttackKey) && !player_status.SpecialAttackMode && player_status.SpecialAttackPermit)
        {
            //�o�����[�h
            this.gameObject.GetComponent<SpriteRenderer>().material.SetColor("_Color", SpecialAttackMyColor);
            PlayerStatusUp();
            game_controller_script.ImageSpecialInto.GetComponent<FillColorChange>().ColorChangeReset();
            player_status.SpecialAttackMode = true;
            player_status.SpecialAttackPermit = false;
        }

    }


    public void ResetAttacks()
    {
        Attack1 = false;
        Attack2 = false;
        AttackEnd = true;
        Attack1_collider_toggle.isOn = false;
        Attack2_collider_toggle.isOn = false;
    }
    public void AttacksPlayStart()
    {
        AttackEnd = false;
        //Attack1ColliderObject.transform.parent.gameObject.SetActive(true);

    }
    public void PlayerStatusUp()
    {
        player_move_script.speed = player_move_script.speed + player_move_script.SpeedIncrease;
        player_move_script.speedRunUp_SpecialMode = player_move_script.speed + 3;
        player_status.Attack = player_status.AttackUp;
        player_move_script.speedSpecialInit = player_move_script.speed;
    }
    public void PlayerStatusReset()
    {
        player_move_script.speed = player_move_script.speedInit;
        player_status.Attack = player_status.InitAttack;

    }

    public void AttacksEnd()
    {
        AttackEnd = true;
        Attack1_collider_toggle.isOn = false;
        Attack2_collider_toggle.isOn = false;
        if (enemy != null)
        {

            enemy = null;
        }

        //Attack1ColliderObject.transform.parent.gameObject.SetActive(false);
    }

    public void Attack1PlayStart()
    {
        Attack1 = true;
        Attack1_collider_toggle.isOn = true;
    }
    public void Attack2PlayStart()
    {
        Attack2_collider_toggle.isOn = true;
        Attack1 = false;
        Attack2 = false;
        Attack2End = true;
        NowTime = 0;
    }
    public void GunFireAttack()
    {
        //�e�𔭎˂���Ƃ��̊֐�
        gun_source.Play();
        GameObject bullet_clone = Instantiate(GunBulletPrefab, GunBulletGoPositionSetObject.transform.position, Quaternion.identity);
        bullet_clone.GetComponent<BulletScript>().StatusSet(this.transform.localScale.x, GunFireSpeed,player_status.Attack_fire, player_status.Attack_fire_KnockPower, MineNameOfBullet.Player);
    }
    public void AttacksMiddle()
    {
        if (AttackColliderMode)
        {
            //���������ꍇ
            SoundChangeAttack.AudioPlay(AttackMode.AttackHit);
            AttackColliderMode = false;
        }else if (!AttackColliderMode)
        {
            //��U��̏ꍇ
            SoundChangeAttack.AudioPlay(AttackMode.AttackNone);
        }

    }


}
