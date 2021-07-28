using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
public class PlayerSelectScript : MonoBehaviour
{

    GameObject GameController;
    ButtonSelectMine button_select_mine;
    GameControllerScript game_controller_script;
    MenuDisplayScript menu_display_script;

    public GameControllerScript.PlayerNowSkin player_now_skin;


    // Start is called before the first frame update
    void Start()
    {
        button_select_mine = this.gameObject.GetComponent<ButtonSelectMine>();
        GameController = GameObject.FindWithTag("GameController");
        game_controller_script = GameController.GetComponent<GameControllerScript>();
        menu_display_script = GameController.GetComponent<MenuDisplayScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (menu_display_script.Display)
        {

        }

    }

    public void OnClick()
    {
        if(player_now_skin != game_controller_script.player_now_skin)
        {
            if (player_now_skin == GameControllerScript.PlayerNowSkin.GunMan)
            {
                game_controller_script.PlayerSkinChange(game_controller_script.PlayerGunMan);
            }
            else if (player_now_skin == GameControllerScript.PlayerNowSkin.SwordMan)
            {
                game_controller_script.PlayerSkinChange(game_controller_script.PlayerSwordMan);
            }
        }

    }
}
