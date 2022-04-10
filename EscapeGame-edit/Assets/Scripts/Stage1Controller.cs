using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stage1Controller : MonoBehaviour
{
    public float PlayerWakeUpTime;

    GameControllerScript game_controller;

    GameObject Player;

    PlayerStatus player_status;
    PlayerSwordManControllerScript player_controller;
    Animator player_anim;
    StageControllerScript stage_controller;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        player_anim = Player.GetComponent<Animator>();
        player_status = Player.GetComponent<PlayerStatus>();
        player_controller = Player.GetComponent<PlayerSwordManControllerScript>();
        game_controller = GameObject.FindWithTag("GameController").GetComponent<GameControllerScript>();
        stage_controller = this.gameObject.GetComponent<StageControllerScript>();
        StartCoroutine(WakeUpPlayer(PlayerWakeUpTime));
    }

    // Update is called once per frame
    void Update()
    {
        if(Player == null){
            Player = GameObject.FindWithTag("Player");
        }
    }

    IEnumerator WakeUpPlayer(float time){
        yield return new WaitForSeconds(time);
        // game_controller.ReloadPlayerChange(GameControllerScript.PlayerNowSkin.SwordMan);
        stage_controller.MenuDisplayPermitSend(true);
    }
}
