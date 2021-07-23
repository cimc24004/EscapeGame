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

    public bool WeaponChange;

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
        if(Player == null)
        {
            Player = GameObject.FindWithTag("Player");
        }
        if(player_stauts == null && player_controller == null && player_gun_man_controller == null && player_move == null && player_gun_man_move == null)
        {
            player_stauts = Player.GetComponent<PlayerStatus>();
            player_controller = Player.GetComponent<PlayerSwordManControllerScript>();
            player_gun_man_controller = Player.GetComponent<PlayerGunManControllerScript>();
            player_move = Player.GetComponent<PlayerMoveScript>();
            player_gun_man_move = Player.GetComponent<PlayerGunManMoveScript>();
        }
    }

    public void AttackDownEvent()
    {
        Debug.Log("HelloDownNow");
        if (player_controller != null)
        {
            player_controller.TouchDown = true;
            player_controller.AttackGoAndBigAttackStore();

            Debug.Log("HelloPlayerController‚ ‚é‚æ");
            if (!player_move.RollMode && !player_controller.BlockMode && player_controller.AttackEnd)
            {
               // player_controller.TouchAttack = true;
            }
        }else if(player_gun_man_controller != null)
        {
            if (!player_gun_man_move.RollMode && player_gun_man_controller.AttackEnd)
            {
                player_gun_man_controller.TouchAttack = true;
            }
            ImageChange Image_change = this.transform.GetChild(0).gameObject.GetComponent<ImageChange>();
            if (Image_change.MyNumber == 0)
            {
                Image_change.ImageChangeGo(1);
                WeaponChange = false;
            }
            else if (Image_change.MyNumber == 1)
            {
                Image_change.ImageChangeGo(0);
                WeaponChange = true;
            }
        }


    }

    public void AttackUpEvent()
    {
        player_controller.TouchDown = false;
        player_controller.AttackUpAndBIgAttackStore();
        //player_controller.StoreReset();
        player_controller.TouchAttack = false;
        Debug.Log("˜b‚µ‚½‚æ!!!upeVENT");

    }

    public void WeaponChangeEvent()
    {
        if(player_gun_man_controller != null)
        {
            if (!player_gun_man_move.RollMode && player_gun_man_controller.AttackEnd)
            {
                player_gun_man_controller.TouchChangeWeapon = true;
            }
            ImageChange Image_change = this.transform.GetChild(0).gameObject.GetComponent<ImageChange>();
            if(Image_change.MyNumber == 0)
            {
                Image_change.ImageChangeGo(1);
                WeaponChange = false;
            }
            else if(Image_change.MyNumber == 1)
            {
                Image_change.ImageChangeGo(0);
                WeaponChange = true;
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
                player_controller.GardOn();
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
                player_controller.GardUp();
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
