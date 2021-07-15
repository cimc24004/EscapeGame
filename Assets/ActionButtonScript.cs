using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionButtonScript : MonoBehaviour
{
    GameObject Player;
    PlayerStatus player_stauts;
    PlayerSwordManControllerScript player_controller;
    PlayerGunManControllerScript player_gun_man_controller;
    PlayerMoveScript player_move;
    PlayerGunManMoveScript player_gun_man_move;

    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        player_stauts = Player.GetComponent<PlayerStatus>();
        player_controller = Player.GetComponent<PlayerSwordManControllerScript>();
        player_gun_man_controller = Player.GetComponent<PlayerGunManControllerScript>();
        player_move = Player.GetComponent<PlayerMoveScript>();
        player_gun_man_move = Player.GetComponent<PlayerGunManMoveScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AttackEvent()
    {
        if(player_controller != null)
        {
            if (!player_move.RollMode && !player_controller.BlockMode && player_controller.AttackEnd)
            {
                player_controller.TouchAttack = true;
            }
        }else if(player_gun_man_controller != null)
        {
            if (!player_gun_man_move.RollMode && player_gun_man_controller.AttackEnd)
            {
                player_gun_man_controller.TouchAttack = true;
            }
        }

    }

    public void WeaponChangeEvent()
    {
        Debug.Log("HelloWrold WeaponChangeEvent ButtonCLick");
        if(player_gun_man_controller != null)
        {
            if (!player_gun_man_move.RollMode && player_gun_man_controller.AttackEnd)
            {
                player_gun_man_controller.TouchChangeWeapon = true;
            }
        }
    }
    public void EscapeEvent()
    {
        if (player_controller != null)
        {
            if (!player_move.RollMode && !player_controller.BlockMode)
            {
                player_controller.TouchEscape = true;
            }
        }
        else if(player_gun_man_controller != null)
        {
            if (!player_gun_man_move.RollMode)
            {
                player_gun_man_controller.TouchEscape = true;
            }
        }

    }

    public void GardEvent()
    {
        if(player_controller != null)
        {
            if (!player_move.RollMode && !player_controller.BlockMode)
            {
                player_controller.TouchGard = true;
            }
        }

    }

    public void GardEventUp()
    {
        if(player_controller != null)
        {
            if (!player_move.RollMode)
            {
                player_controller.BlockReset();
                player_controller.TouchGard = false;
            }
        }
    }

   

    public void AwakingEvent()
    {
        if(player_controller != null)
        {
            player_controller.TouchAwakeing = true;
        }else if(player_gun_man_controller != null)
        {
            player_gun_man_controller.TouchAwakeing = true;
        }
    }
}
