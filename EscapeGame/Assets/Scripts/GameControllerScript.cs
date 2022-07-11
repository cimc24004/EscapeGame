using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using Sirenix.OdinInspector;
public class GameControllerScript : MonoBehaviour
{
    public enum PlayerNowSkin
    {
        SwordMan,
        GunMan
    }
    public ChaseCameraToPlayer chase_camera_to_player;

    public GameObject BackGroundCamera;
    public GameObject AttackSoundObject;
    public GameObject GardSoundObject;
    public GameObject AttackedSoundObject;
    public GameObject DeadSoundObject;
    public GameObject BigAttackOrStoreChangeAudioObject;

    public bool PermitEvent = true;
    public bool PermitEscMenuOpen = true;

    public bool PermitTabMenuOpen = true;

    public GameObject HPbars, SpecialBars, SteminaBars;
    

    public Image ImageHPInto;
    public Image ImageSpecialInto;
    public Image ImageSteminaInto;
    public Text CharactorDetailText;

    public PlayerNowSkin player_now_skin;
    GameObject Player;

    public bool Create;

    public GameObject PlayerSwordMan;
    public GameObject PlayerGunMan;

    GameObject DontDestroyOnLoadObject;

    StatusSave status_save;

    PlayerStatus player_status;
    PlayerStatusGunMan player_status_gun_man;
    PlayerGunManControllerScript player_controller_gun_man;
    PlayerSwordManControllerScript player_controller_sowrd_man;

    GroundCheckScript ground_check_script;

    public Image PlayerIconImage;

    public Sprite PlayerGunManSprite;
    public Sprite PlayerSwordManSprite;

    private bool GroundMode;
    private InputAction input_action;
    private PlayerInput player_input;
    public bool PlayerSkinChangeMode;
    public SimpleItemMenuScript simple_item_menu;
    private GameControllerSoundChange game_controller_sound_change;
    //private 
    // Start is called before the first frame update
    private void Awake() {
        BackGroundCamera = GameObject.FindWithTag("BackgroundCamera");
    }
    void Start()
    {
        DontDestroyOnLoadObject = GameObject.FindWithTag("DontDestroyOnLoad");
        status_save = this.gameObject.GetComponent<StatusSave>();
        Player = GameObject.FindWithTag("Player");
        game_controller_sound_change = this.gameObject.GetComponent<GameControllerSoundChange>();
        player_input = this.gameObject.GetComponent<PlayerInput>();
        player_status = Player.GetComponent<PlayerStatus>();
        if (Player.GetComponent<PlayerStatusGunMan>() != null)
        {
            player_now_skin = PlayerNowSkin.GunMan;
        }
        else if (Player.GetComponent<PlayerStatus>() != null)
        {
            player_now_skin = PlayerNowSkin.SwordMan;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (player_input.currentActionMap["SimpleItemUse_1"].triggered)
        {

            Dictionary<string, float> item = new Dictionary<string, float>() {
                {
                    "HP", player_status.HP + 50
                }
            };
            if(player_status.HP < 100)
            {
                simple_item_menu.ItemUse_1(item);
            }
        }
    }
    public void ReloadPlayerChange(PlayerNowSkin player_now_skin){
        GameObject Player = GameObject.FindWithTag("Player");
        GroundCheckScript ground_check_script = Player.GetComponent<PlayerSwordManControllerScript>().Ground.GetComponent<GroundCheckScript>();

        HPbars.SetActive(true);
        SpecialBars.SetActive(true);

        Vector2 SetPosition = Player.transform.position;
        
        status_save.DefaultObject = ground_check_script.DefaultParentGame;

        Destroy(Player);
        if(player_now_skin == PlayerNowSkin.GunMan){
            GameObject PlayerNow = Instantiate(PlayerGunMan, SetPosition, Quaternion.identity, DontDestroyOnLoadObject.transform);
            PlayerStatusGunMan player_status_gun_man = PlayerNow.GetComponent<PlayerStatusGunMan>();
            
            ImageSpecialInto.fillAmount = player_status_gun_man.SpecialAttackRange / 100.0f;
            ImageHPInto.fillAmount = player_status_gun_man.HP / 100.0f;
        
        }else if(player_now_skin == PlayerNowSkin.SwordMan){
            GameObject PlayerNow = Instantiate(PlayerSwordMan, SetPosition, Quaternion.identity);
            PlayerStatus player_status = PlayerNow.GetComponent<PlayerStatus>();
            PlayerNow.transform.Find("GroundCheck").GetComponent<GroundCheckScript>().DefaultParentGame = status_save.DefaultObject;
            
            ImageSpecialInto.fillAmount = player_status.SpecialAttackRange / 100.0f;
            ImageHPInto.fillAmount = player_status.HP/ 100.0f;
        }
    }
    public void PlayerSkinChange(GameObject ChangePlayer)
    {
        PlayerSkinChangeMode = true;
        Player = GameObject.FindWithTag("Player");
        Vector3 PlayerNewPositionSet;
        player_status = Player.GetComponent<PlayerStatus>();
        player_status_gun_man = Player.GetComponent<PlayerStatusGunMan>();

        status_save.MyPosition = Player.transform.position;

        ground_check_script = Player.transform.Find("GroundCheck").gameObject.GetComponent<GroundCheckScript>();
        GroundMode = ground_check_script.Ground;
        if (!GroundMode)
        {
            return;
        }
        if (GroundMode)
        {
             PlayerNewPositionSet = new Vector3(status_save.MyPosition.x, status_save.MyPosition.y + 1, status_save.MyPosition.z);
        }
        else
        {
            PlayerNewPositionSet = status_save.MyPosition;
        }
        if (player_status != null)
        {
            status_save.HP = player_status.HP;
            status_save.Attack = player_status.Attack;
            status_save.InitAttack = player_status.InitAttack;

            status_save.AttackUp = player_status.AttackUp;
            status_save.Defense = player_status.Defense;

            status_save.SpecialAttackIncreaseTime = player_status.SpecialAttackIncreaseTime;
            status_save.SpecialAttackIncreaseTimeForIncreaseGeji = player_status.SpecialAttackIncreaseTimeForIncreaseGeji;
            status_save.SpecialAttackRange = player_status.SpecialAttackRange;

            status_save.SpecialAttackDecreaseTime = player_status.SpecialAttackDecreaseTime;
            status_save.SpecialAttackDecreaseTimeForDecreaseGeji = player_status.SpecialAttackDecreaseTimeForDecreaseGeji;
            status_save.DefaultObject = ground_check_script.DefaultParentGame;

        }
        else if(player_status_gun_man != null)
        {
            status_save.HP = player_status_gun_man.HP;
            status_save.Attack = player_status_gun_man.Attack;
            status_save.InitAttack = player_status_gun_man.InitAttack;

            status_save.AttackUp = player_status_gun_man.AttackUp;
            status_save.Defense = player_status_gun_man.Defense;

            status_save.SpecialAttackIncreaseTime = player_status_gun_man.SpecialAttackIncreaseTime;
            status_save.SpecialAttackIncreaseTimeForIncreaseGeji = player_status_gun_man.SpecialAttackIncreaseTimeForIncreaseGeji;
            status_save.SpecialAttackRange = player_status_gun_man.SpecialAttackRange;

            status_save.SpecialAttackDecreaseTime = player_status_gun_man.SpecialAttackDecreaseTime;
            status_save.SpecialAttackDecreaseTimeForDecreaseGeji = player_status_gun_man.SpecialAttackDecreaseTimeForDecreaseGeji;
            status_save.DefaultObject = ground_check_script.DefaultParentGame;
        }
        Destroy(Player);
        GameObject PlayerNew = Instantiate(ChangePlayer, PlayerNewPositionSet, Quaternion.identity);
        ground_check_script = PlayerNew.transform.Find("GroundCheck").gameObject.GetComponent<GroundCheckScript>();
        player_controller_gun_man = PlayerNew.GetComponent<PlayerGunManControllerScript>();
        player_controller_sowrd_man = PlayerNew.GetComponent<PlayerSwordManControllerScript>();
        if (PlayerNew.GetComponent<PlayerStatus>() != null)
        {
            player_status = PlayerNew.GetComponent<PlayerStatus>();

            player_status.HP = status_save.HP;
            player_status.Attack = status_save.Attack;
            player_status.AttackUp = status_save.AttackUp;
            
            player_status.Defense = status_save.Defense;
            player_status.InitAttack = status_save.InitAttack;

            player_status.KnockPower = status_save.KnockPower;

            player_status.SpecialAttackRange = status_save.SpecialAttackRange;

            player_status.SpecialAttackDecreaseTime = status_save.SpecialAttackDecreaseTime;
            player_status.SpecialAttackDecreaseTimeForDecreaseGeji = status_save.SpecialAttackDecreaseTimeForDecreaseGeji;
            
            player_controller_sowrd_man.time = 0;
            player_controller_sowrd_man.time_2 = 0;

            player_status.SpecialAttackIncreaseTime = status_save.SpecialAttackIncreaseTime;
            player_status.SpecialAttackIncreaseTimeForIncreaseGeji = status_save.SpecialAttackIncreaseTimeForIncreaseGeji;
            ground_check_script.DefaultParentGame = status_save.DefaultObject;

            PlayerIconImage.sprite = PlayerSwordManSprite;
            game_controller_sound_change.ManSoundChangeGo(GameControllerScript.PlayerNowSkin.SwordMan);
            player_now_skin = PlayerNowSkin.SwordMan;
        }
        else if (PlayerNew.GetComponent<PlayerStatusGunMan>() != null)
        {
            player_status_gun_man = PlayerNew.GetComponent<PlayerStatusGunMan>();

            player_status_gun_man.HP = status_save.HP;
            player_status_gun_man.Attack = status_save.Attack;
            player_status_gun_man.AttackUp = status_save.AttackUp;
            
            player_status_gun_man.Defense = status_save.Defense;
            player_status_gun_man.InitAttack = status_save.InitAttack;

            player_status_gun_man.KnockPower = status_save.KnockPower;

            player_status_gun_man.SpecialAttackRange = status_save.SpecialAttackRange;

            player_status_gun_man.SpecialAttackDecreaseTime = status_save.SpecialAttackDecreaseTime;
            player_status_gun_man.SpecialAttackDecreaseTimeForDecreaseGeji = status_save.SpecialAttackDecreaseTimeForDecreaseGeji;

            player_status_gun_man.SpecialAttackIncreaseTime = status_save.SpecialAttackIncreaseTime;
            player_status_gun_man.SpecialAttackIncreaseTimeForIncreaseGeji = status_save.SpecialAttackIncreaseTimeForIncreaseGeji;

            player_controller_gun_man.time = 0;
            player_controller_gun_man.time_2 = 0;

            ground_check_script.DefaultParentGame = status_save.DefaultObject;

            PlayerIconImage.sprite = PlayerGunManSprite;
            game_controller_sound_change.ManSoundChangeGo(GameControllerScript.PlayerNowSkin.GunMan);
            player_now_skin = PlayerNowSkin.GunMan;
        }
        if (ground_check_script != null)
        {
            if (GroundMode)
            {

                //PlayerNew.transform.parent.position = new Vector3(status_save.MyPosition.x, status_save.MyPosition.y + 1, status_save.MyPosition.z);
            //Player.transform.position = new Vector3(status_save.MyPosition.x, status_save.MyPosition.y + 1, status_save.MyPosition.z);
            }
        }
    }



}
