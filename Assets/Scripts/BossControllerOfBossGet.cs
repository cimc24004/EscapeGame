using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossControllerOfBossGet : MonoBehaviour
{
    public GameObject BossGet;
    PlayerStatus player_status;
    PlayerSwordManControllerScript player_sword_man_controller;

    PlayerStatusGunMan player_status_gun_man;
    PlayerGunManControllerScript player_gun_man_controller;

    GameObject Player;
    GameControllerScript GameControllerScript;
    GameObject GameController;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        GameController = GameObject.FindWithTag("GameController");
        GameControllerScript = GameController.GetComponent<GameControllerScript>();
        player_status_gun_man = Player.GetComponent<PlayerStatusGunMan>();
        player_status = Player.GetComponent<PlayerStatus>();
        if(BossGet == null){
            BossGet = GameObject.FindWithTag("Boss");
        }
        // if (GameControllerScript.PlayerSkinChangeMode)
        // {
        //     if (GameControllerScript.player_now_skin == GameControllerScript.PlayerNowSkin.SwordMan && player_status != null)
        //     {
        //         player_sword_man_controller = Player.GetComponent<PlayerSwordManControllerScript>();
        //         player_status.HPSet(100);
        //         player_sword_man_controller.BlockMode = false;
        //         player_sword_man_controller.ResetAttacks();
        //         player_sword_man_controller.BlockPermit = true;
        //     }
        //     else if (GameControllerScript.player_now_skin == GameControllerScript.PlayerNowSkin.GunMan && player_status_gun_man != null)
        //     {
        //         player_gun_man_controller = Player.GetComponent<PlayerGunManControllerScript>();
        //         player_status_gun_man.HPSet(100);
        //         player_gun_man_controller.ResetAttacks();
        //     }
        // }




    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
