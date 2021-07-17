using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
            if (game_controller_script.player_now_skin == GameControllerScript.PlayerNowSkin.GunMan)
            {
                if (game_controller_script.player_now_skin == player_now_skin)
                {
                    Debug.Log("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa111111111111");
                    button_select_mine.SelectGO();
                }
            }
            else if (game_controller_script.player_now_skin == GameControllerScript.PlayerNowSkin.SwordMan)
            {
                if (game_controller_script.player_now_skin == player_now_skin)
                {
                    Debug.Log("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa2222222222222222222");
                    button_select_mine.SelectGO();
                }
            }
        }
        else
        {

        }

    }

    public void OnClick()
    {

    }
}
