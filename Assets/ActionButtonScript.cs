using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionButtonScript : MonoBehaviour
{
    GameObject Player;
    PlayerStatus player_stauts;
    PlayerControllerScript player_controller;
    PlayerMoveScript player_move;

    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        player_stauts = Player.GetComponent<PlayerStatus>();
        player_controller = Player.GetComponent<PlayerControllerScript>();
        player_move = Player.GetComponent<PlayerMoveScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AttackEvent()
    {
        player_controller.TouchAttack = true;
    }

    public void EscapeEvent()
    {
        player_controller.TouchEscape = true;
    }

    public void GardEvent()
    {
        player_controller.TouchGard = true;
    }

    public void GardEventUp()
    {
        player_controller.BlockReset();
        player_controller.TouchGard = false;
    }

    public void AwakingEvent()
    {
        player_controller.TouchAwakeing = true;
    }
}
