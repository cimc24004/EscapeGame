using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSelectScript : MonoBehaviour
{
    ButtonSelectMine button_select_mine;
    GameControllerScript game_controller_script;

    public GameControllerScript.PlayerNowSkin player_now_skin;
    // Start is called before the first frame update
    void Start()
    {
        button_select_mine = this.gameObject.GetComponent<ButtonSelectMine>();
        game_controller_script = GameObject.FindWithTag("GameController").GetComponent<GameControllerScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if(game_controller_script.player_now_skin == GameControllerScript.PlayerNowSkin.GunMan)
        {
            if(game_controller_script.player_now_skin == player_now_skin)
            {
                button_select_mine.SelectGO();
            }
        }else if(game_controller_script.player_now_skin == GameControllerScript.PlayerNowSkin.SwordMan)
        {
            if (game_controller_script.player_now_skin == player_now_skin)
            {
                button_select_mine.SelectGO();
            }
        }
    }

    public void OnClick()
    {

    }
}
