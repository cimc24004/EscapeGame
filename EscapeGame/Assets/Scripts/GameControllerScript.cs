using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using Sirenix.OdinInspector;
public class GameControllerScript : MonoBehaviour
{

    public static GameControllerScript game_controller_script;
    public GameObject BackGroundCamera;

    public bool PermitEvent = true;
    public bool PermitEscMenuOpen = true;

    public bool PermitTabMenuOpen = true;

    public GameObject HPbars, SpecialBars, SteminaBars;
    

    public Image ImageHPInto;
    public Image ImageSpecialInto;
    public Image ImageSteminaInto;
    public Text CharactorDetailText;

    GameObject Player;

    public bool Create;

    public GameObject PlayerSwordMan;
    public GameObject PlayerGunMan;

    GameObject DontDestroyOnLoadObject;

    StatusSave status_save;

    PlayerStatus player_status;


    public Image PlayerIconImage;

    public Sprite PlayerGunManSprite;
    public Sprite PlayerSwordManSprite;

    private bool GroundMode;
    private InputAction input_action;
    private PlayerInput player_input;
    public bool PlayerSkinChangeMode;
    public SimpleItemMenuScript simple_item_menu;
    public GameObject position_decide;
    public GameObject AttackedSoundObject;
    public GameObject DeadSoundObject;
    public GameObject GardSoundObject;
    //private 
    // Start is called before the first frame update
    private void Awake() {
        BackGroundCamera = GameObject.FindWithTag("BackgroundCamera");
        game_controller_script = this;
    }
    void Start()
    {
        DontDestroyOnLoadObject = GameObject.FindWithTag("DontDestroyOnLoad");
        position_decide = GameObject.FindWithTag("PositionDecideObject");
        status_save = this.gameObject.GetComponent<StatusSave>();
        Player = GameObject.FindWithTag("Player");
        player_input = this.gameObject.GetComponent<PlayerInput>();
        player_status = Player.GetComponent<PlayerStatus>();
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
}
